using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SILA.Web.Data;
using SILA.Web.Data.Seed;
using SILA.Web.Models.Entities;
using SILA.Web.Services.Implementations;
using SILA.Web.Services.Interfaces;

// Set WebRootPath as part of builder creation; WebApplicationBuilder does not
// allow changing host configuration after CreateBuilder has returned.
var webRoot = FindWebRoot(Directory.GetCurrentDirectory(), AppContext.BaseDirectory);
var builder = WebApplication.CreateBuilder(new WebApplicationOptions
{
    Args = args,
    WebRootPath = webRoot
});

static string? FindWebRoot(params string[] startPaths)
{
    foreach (var startPath in startPaths)
    {
        var directory = new DirectoryInfo(startPath);
        while (directory is not null)
        {
            var candidates = new[]
            {
                Path.Combine(directory.FullName, "wwwroot"),
                Path.Combine(directory.FullName, "SILA.Web", "wwwroot"),
                Path.Combine(directory.FullName, "src", "SILA.Web", "wwwroot")
            };

            var match = candidates.FirstOrDefault(path => File.Exists(Path.Combine(path, "css", "site.css")));
            if (match is not null)
                return match;

            directory = directory.Parent;
        }
    }

    return null;
}

builder.Services.AddSingleton(sp =>
    new SILA.Web.Services.Localization.JsonLocalizationStore(builder.Environment.ContentRootPath));
builder.Services.AddScoped<SILA.Web.Services.Localization.IAppLocalizer, SILA.Web.Services.Localization.JsonAppLocalizer>();
builder.Services.AddSingleton<Microsoft.Extensions.Localization.IStringLocalizerFactory, SILA.Web.Services.Localization.JsonStringLocalizerFactory>();

builder.Services.AddControllersWithViews()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (_, factory) =>
            factory.Create(typeof(SILA.Web.Services.Localization.JsonAppLocalizer));
    });

// 2. Database Connection
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=(localdb)\\mssqllocaldb;Database=SilaDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity configuration
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.User.RequireUniqueEmail = true;
    options.SignIn.RequireConfirmedEmail = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// 4. Authentication Cookie Configuration
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.Name = ".SILA.Auth";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
    options.SlidingExpiration = true;
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Domain services
builder.Services.AddScoped<IOrganizationService, OrganizationService>();
builder.Services.AddScoped<IVerificationService, VerificationService>();
builder.Services.AddScoped<IOwnershipService, OwnershipService>();
builder.Services.AddScoped<INotificationService, NotificationService>();
builder.Services.AddScoped<IStatusHistoryService, StatusHistoryService>();
builder.Services.AddScoped<IMaterialListingService, MaterialListingService>();
builder.Services.AddScoped<IMaterialOrderService, MaterialOrderService>();
builder.Services.AddScoped<IManufacturingRequestService, ManufacturingRequestService>();
builder.Services.AddTransient<IEmailSender, EmailSender>();

var app = builder.Build();

// Apply migrations automatically for local development databases, even when the
// IDE starts the app as Production. Never auto-migrate a remote production DB.
var usesLocalDb = connectionString.Contains("(localdb)", StringComparison.OrdinalIgnoreCase);
if (app.Environment.IsDevelopment() || usesLocalDb)
{
    await using (var scope = app.Services.CreateAsyncScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseMigrations");
        try
        {
            await context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Could not apply database migrations to the local database. Database-backed pages may be unavailable.");
        }
    }
}

// 6. Automatic Role and Admin Seeding in Development
if (app.Environment.IsDevelopment())
{
    await DbSeeder.SeedAsync(app.Services);
}

if (app.Environment.IsDevelopment() || usesLocalDb)
{
    await DemoCatalogSeeder.SeedAsync(app.Services);
}

// 7. Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var httpsPortConfigured = app.Configuration["ASPNETCORE_HTTPS_PORT"]
    ?? app.Configuration["HTTPS_PORT"];
if (!usesLocalDb || !string.IsNullOrWhiteSpace(httpsPortConfigured))
{
    app.UseHttpsRedirection();
}
// Serve files directly from wwwroot in both development and published deployments.
var formattingCultures = new[] { new System.Globalization.CultureInfo("en") };
var uiCultures = new[]
{
    new System.Globalization.CultureInfo("en"),
    new System.Globalization.CultureInfo("ar")
};
var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new Microsoft.AspNetCore.Localization.RequestCulture("en", "en"),
    SupportedCultures = formattingCultures,
    SupportedUICultures = uiCultures
};
localizationOptions.RequestCultureProviders.Clear();
localizationOptions.RequestCultureProviders.Add(new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider());
app.UseRequestLocalization(localizationOptions);

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
