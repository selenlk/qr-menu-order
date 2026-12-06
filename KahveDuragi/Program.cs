using System.Globalization;
using KahveDuragi.Data;
using KahveDuragi.Services;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------- Servisler ----------------

// MVC: Controller + View
builder.Services.AddControllersWithViews();

// Entity Framework Core - SQL Server LocalDB
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Sepeti Session'da tuttuğumuz için Session altyapısı
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(3);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "KahveDuragi.Session";
});

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<CartService>();

var app = builder.Build();

// ---------------- Kültür (tr-TR) ----------------
// Fiyatlarda virgül kullanabilmek ve "45,50" gibi girdilerin doğru bind edilmesi için.
var turkish = new CultureInfo("tr-TR");
CultureInfo.DefaultThreadCurrentCulture = turkish;
CultureInfo.DefaultThreadCurrentUICulture = turkish;

app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(turkish),
    SupportedCultures = new List<CultureInfo> { turkish },
    SupportedUICultures = new List<CultureInfo> { turkish }
});

// ---------------- Pipeline ----------------

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Menu/Hata");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();        // UseRouting'den sonra, endpoint'lerden önce olmalı
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Menu}/{action=Index}/{id?}");

// ---------------- Veritabanı: oluştur / güncelle / örnek veri ----------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Migration eklenmişse onları uygula, eklenmemişse şemayı doğrudan oluştur.
    // Böylece projeyi ilk kez açan kişi hiçbir komut yazmadan F5'e basabilir.
    if (db.Database.GetMigrations().Any())
        db.Database.Migrate();
    else
        db.Database.EnsureCreated();

    DbSeeder.Seed(db);
}

app.Run();
