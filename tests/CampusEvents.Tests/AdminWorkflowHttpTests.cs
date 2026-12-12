using System.Net;
using System.Text.RegularExpressions;
using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Time.Testing;

namespace CampusEvents.Tests;

public class AdminWorkflowHttpTests
{
    private const string Password = "CampusTestPassword1!";
    private static FakeTimeProvider Clock()
    {
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 4, 15, 16, 0, 0, TimeSpan.Zero));
        clock.SetLocalTimeZone(TimeZoneInfo.CreateCustomTimeZone("CEMS-Test-UTC-04", TimeSpan.FromHours(-4), "CEMS Test", "CEMS Test"));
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
    private static async Task<(string Participant, string Admin)> Accounts(WebApplicationFactory<Program> host)
    {
        using var scope = host.Services.CreateScope(); var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>(); var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { RoleNames.Administrator, RoleNames.Organizer }) if (!await roles.RoleExistsAsync(role)) Assert.True((await roles.CreateAsync(new IdentityRole(role))).Succeeded);
        var participant = new ApplicationUser { UserName = "participant@tests.local", Email = "participant@tests.local", DisplayName = "Participant" };
        var admin = new ApplicationUser { UserName = "admin@tests.local", Email = "admin@tests.local", DisplayName = "Administrator" };
        Assert.True((await users.CreateAsync(participant, Password)).Succeeded); Assert.True((await users.CreateAsync(admin, Password)).Succeeded); Assert.True((await users.AddToRoleAsync(admin, RoleNames.Administrator)).Succeeded);
        return (participant.Id, admin.Id);
    }
    private static async Task SignIn(HttpClient client, string email, string returnUrl = "/Events")
    {
        var token = await Token(client, "/Account/Login"); using var response = await client.PostAsync("/Account/Login", new FormUrlEncodedContent(new Dictionary<string,string> { ["Email"] = email, ["Password"] = Password, ["ReturnUrl"] = returnUrl, ["__RequestVerificationToken"] = token }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    [Theory]
    [InlineData("/Admin")]
    [InlineData("/Admin/Events")]
    [InlineData("/AdminUsers")]
    [InlineData("/AdminCategories")]
    public async Task AdminRoutes_RequireAdministrator(string path)
    {
        await using var db = await IsolatedSqlServerDatabase.CreateAsync(); using var host = Host(db); await Accounts(host); using var browser = Browser(host);
        await SignIn(browser, "participant@tests.local"); using var response = await browser.GetAsync(path);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode); Assert.Equal("/Account/AccessDenied", new Uri(new Uri("https://localhost"), response.Headers.Location!).AbsolutePath);
    }

    [Fact]
    public async Task Categories_CaseVariantNamesConflict()
    {
        await using var db = await IsolatedSqlServerDatabase.CreateAsync(); using var host = Host(db); await Accounts(host); using var admin = Browser(host);
        await SignIn(admin, "admin@tests.local", "/AdminCategories");
        var token = await Token(admin, "/AdminCategories/Create");
        using var first = await admin.PostAsync("/AdminCategories/Create", new FormUrlEncodedContent(new Dictionary<string,string> { ["Name"]="Music", ["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        token = await Token(admin, "/AdminCategories/Create");
        using var second = await admin.PostAsync("/AdminCategories/Create", new FormUrlEncodedContent(new Dictionary<string,string> { ["Name"]="music", ["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode); Assert.Contains("already exists", await second.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        await using var check = db.CreateContext(); Assert.Equal(1, await check.Categories.CountAsync());
    }

    [Fact]
    public async Task AdminEvents_PaginatesAllStatusesAndCancellationRetainsOwner()
    {
        await using var db = await IsolatedSqlServerDatabase.CreateAsync(); using var host = Host(db);
        var (participantId, _) = await Accounts(host);
        using (var scope = host.Services.CreateScope())
        {
            var users = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var owner = await users.FindByIdAsync(participantId); Assert.NotNull(owner);
            Assert.True((await users.AddToRoleAsync(owner!, RoleNames.Organizer)).Succeeded);
        }
        int categoryId; int cancelId = 0;
        await using (var context = db.CreateContext())
        {
            var category = new Category { Name = "Oversight Test" }; context.Categories.Add(category); await context.SaveChangesAsync(); categoryId = category.Id;
            for (var i = 0; i < 11; i++)
            {
                var status = i % 3 == 0 ? EventStatus.Draft : i % 3 == 1 ? EventStatus.Published : EventStatus.Cancelled;
                var start = Clock().GetLocalNow().DateTime.AddDays(i + 1);
                var item = new Event { Title = $"Oversight Event {i:D2}", Description = "Admin paging", Location = "Campus", CategoryId = categoryId,
                    OrganizerId = participantId, Status = status, StartDateTime = start, EndDateTime = start.AddHours(1), Capacity = 10, CreatedAt = Clock().GetLocalNow().DateTime };
                context.Events.Add(item); if (i == 1) { await context.SaveChangesAsync(); cancelId = item.Id; }
            }
            await context.SaveChangesAsync();
        }
        using var admin = Browser(host); await SignIn(admin, "admin@tests.local", "/Admin/Events");
        using var firstPage = await admin.GetAsync("/Admin/Events?pageSize=10"); Assert.Equal(HttpStatusCode.OK, firstPage.StatusCode);
        var firstHtml = await firstPage.Content.ReadAsStringAsync(); Assert.Contains("Page 1 of 2", firstHtml); Assert.Contains("Oversight Event 00", firstHtml);
        using var lastPage = await admin.GetAsync("/Admin/Events?page=999&pageSize=10"); Assert.Contains("Page 2 of 2", await lastPage.Content.ReadAsStringAsync());
        using var invalid = await admin.GetAsync("/Admin/Events?pageSize=11"); Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        var token = await Token(admin, "/Admin/Events");
        using var post = await admin.PostAsync($"/Admin/CancelEvent/{cancelId}", new FormUrlEncodedContent(new Dictionary<string,string> { ["page"]="1", ["pageSize"]="10", ["__RequestVerificationToken"]=token }));
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        await using var verify = db.CreateContext(); var saved = await verify.Events.AsNoTracking().SingleAsync(e => e.Id == cancelId);
        Assert.Equal(EventStatus.Cancelled, saved.Status); Assert.Equal(participantId, saved.OrganizerId);
    }

}
