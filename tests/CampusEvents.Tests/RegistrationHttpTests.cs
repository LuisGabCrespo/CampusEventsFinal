using System.Net;
using System.Text.RegularExpressions;
using CampusEvents.Data;
using CampusEvents.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class RegistrationHttpTests
{
    private const string Email = "participant@registration.test";
    private const string Password = "CampusTestPassword1!";
    private static FakeTimeProvider Clock()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
        clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone("CEMS-Registration-UTC-04", TimeSpan.FromHours(-4), "CEMS Test", "CEMS Test"));
        return clock;
    }
    private static string ProjectRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d is not null) { var candidate = Path.Combine(d.FullName, "src", "CampusEvents"); if (File.Exists(Path.Combine(candidate, "CampusEvents.csproj"))) return candidate; d = d.Parent; }
        throw new DirectoryNotFoundException("Cannot locate CampusEvents web project.");
    }
    private static WebApplicationFactory<Program> Host(IsolatedSqlServerDatabase db) => new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
    {
        builder.UseEnvironment("Testing"); builder.UseSetting("ConnectionStrings:DefaultConnection", db.ConnectionString); builder.UseContentRoot(ProjectRoot());
        builder.ConfigureTestServices(services => { services.RemoveAll<DbContextOptions<ApplicationDbContext>>(); services.RemoveAll<ApplicationDbContext>(); services.AddDbContext<ApplicationDbContext>(o => o.UseSqlServer(db.ConnectionString)); services.RemoveAll<TimeProvider>(); services.AddSingleton<TimeProvider>(Clock()); });
    });
    private static HttpClient Browser(WebApplicationFactory<Program> host) => host.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true, BaseAddress = new Uri("https://localhost") });
    private static async Task<string> Token(HttpClient client, string path)
    {
        using var response = await client.GetAsync(path); Assert.Equal(HttpStatusCode.OK, response.StatusCode); var html = await response.Content.ReadAsStringAsync();
        foreach (Match m in Regex.Matches(html, @"<input\b[^>]*>", RegexOptions.IgnoreCase))
        {
            var n = Regex.Match(m.Value, @"\bname\s*=\s*['""]([^'""]+)['""]", RegexOptions.IgnoreCase);
            if (!n.Success || n.Groups[1].Value != "__RequestVerificationToken") continue;
            var v = Regex.Match(m.Value, @"\bvalue\s*=\s*['""]([^'""]+)['""]", RegexOptions.IgnoreCase); Assert.True(v.Success); return WebUtility.HtmlDecode(v.Groups[1].Value);
        }
        throw new InvalidOperationException("Antiforgery token not found.");
    }

    [Fact]
    public async Task Register_ValidPost_PersistsAndConfirms()
    {
        await using var database = await IsolatedSqlServerDatabase.CreateAsync(); using var host = Host(database);
        string userId; int eventId;
        using (var scope = host.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var user = new ApplicationUser { UserName = Email, Email = Email, DisplayName = "Test Participant" };
            Assert.True((await users.CreateAsync(user, Password)).Succeeded); userId = user.Id;
        }
        int categoryId;
        await using (var db = database.CreateContext())
        {
            var category = new Category { Name = "Registration HTTP" }; db.Categories.Add(category); await db.SaveChangesAsync(); categoryId = category.Id;
            var start = Clock().GetLocalNow().DateTime.AddDays(2);
            var item = new Event { Title = "Registration HTTP Event", Description = "Test", Location = "Campus", CategoryId = categoryId,
                OrganizerId = "http-test-organizer", Status = EventStatus.Published, StartDateTime = start, EndDateTime = start.AddHours(1), Capacity = 2, CreatedAt = Clock().GetLocalNow().DateTime };
            db.Users.Add(new ApplicationUser { Id = "http-test-organizer", UserName = "organizer@registration.test", Email = "organizer@registration.test", DisplayName = "Organizer" });
            db.Events.Add(item); await db.SaveChangesAsync(); eventId = item.Id;
        }
        using var browser = Browser(host);
        var loginToken = await Token(browser, "/Account/Login");
        using var login = await browser.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> { ["Email"]=Email,["Password"]=Password,["ReturnUrl"]=$"/Events/Details/{eventId}",["__RequestVerificationToken"]=loginToken }));
        Assert.Equal(HttpStatusCode.Redirect, login.StatusCode);
        var token = await Token(browser, $"/Events/Details/{eventId}");
        using var post = await browser.PostAsync($"/Registrations/Register/{eventId}", new FormUrlEncodedContent(new Dictionary<string,string> { ["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode); Assert.Equal($"/Events/Details/{eventId}", post.Headers.Location?.OriginalString);
        using var details = await browser.GetAsync($"/Events/Details/{eventId}"); Assert.Contains("Registration confirmed", await details.Content.ReadAsStringAsync());
        using var mine = await browser.GetAsync("/Registrations/Mine"); Assert.Contains("Registration HTTP Event", await mine.Content.ReadAsStringAsync());
        await using var verify = database.CreateContext(); Assert.Equal(1, await verify.Registrations.CountAsync(r => r.UserId == userId && r.EventId == eventId));
    }
}
