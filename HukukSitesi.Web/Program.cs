using Microsoft.AspNetCore.Authentication.Cookies;
// Program.cs'nin en üstüne (using kýsýmlarýna) bunlarý eklemeyi unutma:
using Microsoft.EntityFrameworkCore;
using HukukSitesi.API.Data; // HukukContext'in bulunduðu klasör

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<HukukContext>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Index"; // Giriþ yapmayan buraya düþer
        options.AccessDeniedPath = "/Auth/Index"; // Yetkisi yetmeyen buraya düþer
    });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
// ... üst kýsýmlar ayný kalacak ...

app.UseRouting();

// 1. SÝHÝRLÝ SIRALAMA: Önce Kimlik, Sonra Yetki! (Fazlalýklarý sildik)
app.UseAuthentication(); // KÝMLÝK SORGULA (Sen kimsin?)
app.UseAuthorization();  // YETKÝ SORGULA (Girmeye iznin var mý?)

// 2. VARSAYILAN ROTA (Uygulama ilk açýldýðýnda nereye gitsin?)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=KulHome}/{action=Index}/{id?}"); // Admin yerine KulHome yaptýk!

app.Run();