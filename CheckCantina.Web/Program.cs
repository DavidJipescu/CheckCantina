using System.Globalization;
using CheckCantina.Web.Data;
using CheckCantina.Web.Repositories.Implementations;
using CheckCantina.Web.Repositories.Interfaces;
using CheckCantina.Web.Services.Implementations;
using CheckCantina.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

// Cookie Authentication for UPB institutional accounts
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
    });

builder.Services.AddAuthorization();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' nu a fost configurat.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Repositories (DIP)
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICantinaRepository, CantinaRepository>();
builder.Services.AddScoped<IMenuRepository, MenuRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<ICouponRepository, CouponRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// Services with Interface Segregation (ISP)
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<CantinaService>();
builder.Services.AddScoped<ICantinaReadService>(sp => sp.GetRequiredService<CantinaService>());
builder.Services.AddScoped<ICantinaWriteService>(sp => sp.GetRequiredService<CantinaService>());

builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddScoped<IReviewService, ReviewService>();

builder.Services.AddScoped<CouponService>();
builder.Services.AddScoped<ICouponReadService>(sp => sp.GetRequiredService<CouponService>());
builder.Services.AddScoped<ICouponWriteService>(sp => sp.GetRequiredService<CouponService>());
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

var invariantCulture = CultureInfo.InvariantCulture;
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(invariantCulture),
    SupportedCultures = new[] { invariantCulture },
    SupportedUICultures = new[] { invariantCulture }
});

await InitializeDatabaseAsync(app);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

if (!string.IsNullOrEmpty(app.Configuration["ASPNETCORE_HTTPS_PORTS"]))
{
    app.UseHttpsRedirection();
}

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

await app.RunAsync();

static async Task InitializeDatabaseAsync(WebApplication app)
{
    const int maxRetries = 5;
    var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseInitializer");

    for (var attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            var hasMigrations = dbContext.Database.GetMigrations().Any();
            if (hasMigrations)
            {
                await dbContext.Database.MigrateAsync();
            }
            else
            {
                await dbContext.Database.EnsureCreatedAsync();
            }

            await DbInitializer.SeedAsync(dbContext);
            logger.LogInformation("Baza de date CheckCantina a fost inițializată cu succes.");
            return;
        }
        catch (Exception ex) when (attempt < maxRetries)
        {
            logger.LogWarning(
                ex,
                "Încercarea {Attempt}/{MaxRetries} de conectare la PostgreSQL a eșuat. Reîncercare în 2 secunde...",
                attempt,
                maxRetries);

            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}
