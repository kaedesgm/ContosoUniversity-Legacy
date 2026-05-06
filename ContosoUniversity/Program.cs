using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ContosoUniversity.Data;
using ContosoUniversity.Services;

var builder = WebApplication.CreateBuilder(args);

// ── Service registrations ────────────────────────────────────────────────────

// MVC with Razor views (replaces Startup.ConfigureServices AddControllersWithViews)
builder.Services.AddControllersWithViews();

// EF Core – SchoolContext (migrated from Global.asax.cs InitializeDatabase)
// Connection string read from appsettings.json key "ConnectionStrings:DefaultConnection"
builder.Services.AddDbContext<SchoolContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// NotificationService – scoped lifetime (replaces manual instantiation in controllers)
builder.Services.AddScoped<NotificationService>();

// Kestrel – replicate Web.config maxRequestLength (10240 KB) and executionTimeout (3600 s)
builder.WebHost.ConfigureKestrel(options =>
{
    // maxRequestLength=10240 KB / maxAllowedContentLength=10485760 bytes
    options.Limits.MaxRequestBodySize = 10_485_760;
    // executionTimeout=3600 s
    options.Limits.KeepAliveTimeout = TimeSpan.FromSeconds(3600);
    options.Limits.RequestHeadersTimeout = TimeSpan.FromSeconds(3600);
});

// ── Build ────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Database initialisation (migrated from Application_Start InitializeDatabase) ──
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<SchoolContext>();
        DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initialising the database.");
    }
}

// ── Middleware pipeline (order matters) ──────────────────────────────────────

// FilterConfig.RegisterGlobalFilters -> HandleErrorAttribute replaced by UseExceptionHandler
if (!app.Environment.IsDevelopment())
{
    // Replaces HandleErrorAttribute registered in FilterConfig
    app.UseExceptionHandler("/Home/Error");
    // HSTS – enforce HTTPS in non-development environments
    app.UseHsts();
}

// Redirect HTTP -> HTTPS
app.UseHttpsRedirection();

// Serve static files from wwwroot/ (replaces BundleConfig ScriptBundle/StyleBundle –
// jQuery, Bootstrap etc. are referenced by path in Views/_Layout.cshtml)
app.UseStaticFiles();

// Routing – must precede UseAuthorization and MapControllerRoute
app.UseRouting();

// Authorisation
app.UseAuthorization();

// Default controller route – replaces RouteConfig.RegisterRoutes:
//   pattern: {controller=Home}/{action=Index}/{id?}
app.MapDefaultControllerRoute();

app.Run();
