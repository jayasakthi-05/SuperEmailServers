using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using SuperEmailServers.Mvc.Data;
using SuperEmailServers.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

var appDataFolder = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(appDataFolder);

var keysFolder = Path.Combine(appDataFolder, "DataProtection-Keys");
Directory.CreateDirectory(keysFolder);
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keysFolder))
    .SetApplicationName("SuperEmailServers");

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={Path.Combine(appDataFolder, "superemailservers.db")}";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddSingleton<IEmailCatalogService, EmailCatalogService>();
builder.Services.AddScoped<IEmailNotificationService, SmtpEmailNotificationService>();
builder.Services.AddControllersWithViews();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "email-server",
    pattern: "EmailServer",
    defaults: new { controller = "EmailServer", action = "Index" });

app.MapControllerRoute(
    name: "email-management",
    pattern: "email-management",
    defaults: new { controller = "EmailManagement", action = "Index" });

app.MapControllerRoute(
    name: "email-management-pascal",
    pattern: "EmailManagement",
    defaults: new { controller = "EmailManagement", action = "Index" });

app.MapControllerRoute(
    name: "email-migration",
    pattern: "email-migration",
    defaults: new { controller = "EmailMigration", action = "Index" });

app.MapControllerRoute(
    name: "email-migration-pascal",
    pattern: "EmailMigration",
    defaults: new { controller = "EmailMigration", action = "Index" });

app.MapControllerRoute(
    name: "email-service-enquiry",
    pattern: "EmailServiceEnquiry",
    defaults: new { controller = "EmailServiceEnquiry", action = "Index" });

app.MapControllerRoute(
    name: "hybrid-email",
    pattern: "hybrid-email",
    defaults: new { controller = "EmailServices", action = "Details", slug = "hybrid-email" });

app.MapControllerRoute(
    name: "business-email",
    pattern: "business-email",
    defaults: new { controller = "EmailServices", action = "Details", slug = "business-email" });

app.MapControllerRoute(
    name: "titan-business-email",
    pattern: "titan-business-email",
    defaults: new { controller = "EmailServices", action = "Details", slug = "titan-business-email" });

app.MapControllerRoute(
    name: "enterprise-email",
    pattern: "enterprise-email",
    defaults: new { controller = "EmailServices", action = "Details", slug = "enterprise-email" });

app.MapControllerRoute(
    name: "google-workspace",
    pattern: "google-workspace",
    defaults: new { controller = "EmailServices", action = "Details", slug = "google-workspace" });

app.MapControllerRoute(
    name: "microsoft-365",
    pattern: "microsoft-365",
    defaults: new { controller = "EmailServices", action = "Details", slug = "microsoft-365" });

app.MapControllerRoute(
    name: "zoho-mail",
    pattern: "zoho-mail",
    defaults: new { controller = "EmailServices", action = "Details", slug = "zoho-mail" });

app.MapControllerRoute(
    name: "privacy-policy",
    pattern: "privacy-policy",
    defaults: new { controller = "Home", action = "Privacy" });

app.MapControllerRoute(
    name: "terms-and-conditions",
    pattern: "terms-and-conditions",
    defaults: new { controller = "Home", action = "Terms" });

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
