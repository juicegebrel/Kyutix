using Kyutix.Components;
using Kyutix.Data;
using Kyutix.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// ---- Blazor ----
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// ---- Authentication (cookie based) ----
builder.Services.AddCascadingAuthenticationState();
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/access-denied";
        options.Cookie.Name = "kyutix.auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromDays(14);
        options.SlidingExpiration = true;
    });
builder.Services.AddAuthorization();

// ---- Data ----
var connectionString = builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Missing ConnectionStrings:Default");
builder.Services.AddDbContextFactory<AppDbContext>(options => options.UseNpgsql(connectionString));

// ---- App services ----
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<DesignService>();
builder.Services.AddScoped<BookingService>();
builder.Services.AddHttpClient<ImageUploadService>();
builder.Services.AddSingleton(builder.Configuration.GetSection("Shop").Get<ShopOptions>() ?? new ShopOptions());

var app = builder.Build();

// Create the database and (in Development) fill it with demo artists, designs and a demo customer.
var seedDemoData = builder.Configuration.GetValue("Kyutix:SeedDemoData", app.Environment.IsDevelopment());
await DbSeeder.SeedAsync(app.Services, seedDemoData);

// ---- HTTP pipeline ----
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Artist photo uploads live outside wwwroot so they survive rebuilds; serve them under /uploads.
var uploadsPath = Path.Combine(app.Environment.ContentRootPath, "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(uploadsPath),
    RequestPath = "/uploads",
});

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Logging out needs to clear the cookie on a normal HTTP response, so it's a tiny endpoint (CSRF-protected via the form's antiforgery token).
app.MapPost("/auth/logout", async (HttpContext http, [FromForm] string? returnUrl) =>
{
    await http.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    return Results.LocalRedirect(SafeRedirect.Local(returnUrl));
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
