using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using HukukSitesi.API.Data; // Context için gerekli

var builder = WebApplication.CreateBuilder(args);

// --- 1. SERVÝSLERÝN EKLENMESÝ ---

// A. CORS Ýzni (Tarayýcýdan eriþim için)
builder.Services.AddCors(options =>
{
    options.AddPolicy("IzinVer",
        builder =>
        {
            builder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

// B. Veritabaný Servisi
builder.Services.AddDbContext<HukukContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// C. JWT Ayarlarý (Token Doðrulama)
// DÝKKAT: appsettings.json dosyasýnda "JwtSettings:Key" alaný dolu olmalý!
var key = Encoding.ASCII.GetBytes(builder.Configuration["JwtSettings:Key"] ?? "varsayilan_uzun_bir_anahtar_degeri_ata_ki_hata_vermesin");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = false, // Geliþtirme ortamý için kapalý
        ValidateAudience = false
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// --- 2. MIDDLEWARE SIRALAMASI (Çok Önemli) ---

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// A. Statik Dosyalar (Resimler vs. Herkese açýk olsun diye en üste yakýn koyuyoruz)
app.UseStaticFiles();

// B. CORS (Tarayýcý engeline takýlmasýn)
app.UseCors("IzinVer");

// C. Güvenlik (Önce Kimlik, Sonra Yetki)
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();