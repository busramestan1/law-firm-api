using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly HukukContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(HukukContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // Giriş Yapma Endpoint'i
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto model)
        {
            // 1. Kullanıcıyı bul
            var user = await _context.Kullanicilar
                .FirstOrDefaultAsync(x => x.Email == model.Email && x.SifreHash == model.Sifre);

            if (user == null)
                return Unauthorized("Kullanıcı adı veya şifre hatalı.");

            // 2. Token oluştur
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Key"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.KullaniciID.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Rol)
                }),
                Expires = DateTime.UtcNow.AddDays(7), // Token 7 gün geçerli
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            // 3. Token'ı dön
            return Ok(new { Token = tokenString, User = user.AdSoyad });
        }

        // İlk kurulum için Admin oluşturma (Bunu bir kez çalıştırıp sonra silebiliriz veya korumaya alabiliriz)
        [HttpPost("register-admin")]
        public async Task<IActionResult> RegisterAdmin()
        {
            if (await _context.Kullanicilar.AnyAsync())
                return BadRequest("Zaten kullanıcı var.");

            var admin = new Kullanici
            {
                AdSoyad = "Admin User",
                Email = "admin@hukuk.com",
                SifreHash = "123456", // Gerçek hayatta hashlenmeli! Şimdilik düz metin.
                Rol = "Admin",
                OlusturmaTarihi = DateTime.Now
            };

            _context.Kullanicilar.Add(admin);
            await _context.SaveChangesAsync();
            return Ok("Admin kullanıcısı oluşturuldu.");
        }
    }

    // Login için basit bir model
    public class LoginDto
    {
        public string Email { get; set; }
        public string Sifre { get; set; }
    }
}