using CampusEvents.Data;
using CampusEvents.Models;
using CampusEvents.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
// Optional "AppTimeZone" setting (e.g. "America/Puerto_Rico"). When unset, the host's local time zone is used.
var appTimeZoneId = builder.Configuration["AppTimeZone"];
builder.Services.AddSingleton<TimeProvider>(string.IsNullOrWhiteSpace(appTimeZoneId)
    ? TimeProvider.System
    : new ConfiguredTimeZoneTimeProvider(TimeZoneInfo.FindSystemTimeZoneById(appTimeZoneId)));
builder.Services.AddScoped<RegistrationService>();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.SignIn.RequireConfirmedAccount = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

if (app.Environment.IsDevelopment() ||
    app.Environment.IsEnvironment("Testing"))
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}").WithStaticAssets();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    await DbInitializer.SeedAsync(context, services.GetRequiredService<TimeProvider>());
    await IdentitySeedData.SeedAsync(services, builder.Configuration);
}

// Production: migrations are applied deliberately (see README). Identity seeding (roles + the two classroom
// accounts) is opt-in so a freshly migrated database can be bootstrapped without Development mode.
if (!app.Environment.IsDevelopment() && builder.Configuration.GetValue<bool>("Seeding:IdentityOnStartup"))
{
    using var scope = app.Services.CreateScope();
    await IdentitySeedData.SeedAsync(scope.ServiceProvider, builder.Configuration);
}

app.Run();

// Allows the existing integration-test project to host the real application.
public partial class Program { }
