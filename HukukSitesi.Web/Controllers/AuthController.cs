using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using System.Net;
using System.Net.Mail;
using System.IO; // Dosya işlemleri için gerekli

namespace HukukSitesi.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly HukukContext _context;
        private readonly IWebHostEnvironment _env; // Resim kaydetmek için ortam bilgisi

        public AuthController(HukukContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. GİRİŞ VE KAYIT EKRANINI AÇAN METOT
        [HttpGet]
        public IActionResult Index()
        {
            // Kullanıcı zaten giriş yapmışsa yönlendir
            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction("Index", "Admin");
                }
                else
                {
                    return RedirectToAction("Index", "KulHome");
                }
            }
            return View();
        }

        // 2. KAYIT OLMA METODU (POST) - RESİM YÜKLEME DESTEKLİ
        [HttpPost]
        public async Task<IActionResult> Register(string first_name, string last_name, string reg_email, string reg_password, string repeat_password, string phone, string city, IFormFile? ProfilResimDosyasi)
        {
            if (reg_password != repeat_password)
            {
                TempData["Hata"] = "Şifreler uyuşmuyor!";
                return RedirectToAction("Index");
            }

            if (reg_password.Length < 8 || !reg_password.Any(char.IsDigit) || reg_password.All(char.IsLetterOrDigit))
            {
                TempData["Hata"] = "Şifreniz en az 8 karakter olmalı, en az 1 rakam ve 1 özel karakter (!, @, # vb.) içermelidir!";
                return RedirectToAction("Index");
            }

            if (_context.Kullanicilar.Any(x => x.Email == reg_email))
            {
                TempData["Hata"] = "Bu e-posta adresi zaten kullanılıyor!";
                return RedirectToAction("Index");
            }

            // --- PROFİL RESMİ KAYDETME ---
            string profilResimYolu = null;
            if (ProfilResimDosyasi != null && ProfilResimDosyasi.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/profiles");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(ProfilResimDosyasi.FileName);
                var tamYol = Path.Combine(uploadsFolder, dosyaAdi);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await ProfilResimDosyasi.CopyToAsync(stream);
                }
                profilResimYolu = "/uploads/profiles/" + dosyaAdi; // DB'ye bu yol kaydedilecek
            }
            // -----------------------------

            var yeniKullanici = new Kullanici
            {
                AdSoyad = first_name + " " + last_name,
                Email = reg_email,
                SifreHash = SifreleSHA256(reg_password),
                Telefon = phone,
                Sehir = city,
                Rol = "Muvekkil",
                OlusturmaTarihi = DateTime.Now,
                ProfilResimYolu = profilResimYolu // Yeni eklenen alan
            };

            _context.Kullanicilar.Add(yeniKullanici);
            _context.SaveChanges();

            TempData["Basari"] = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
            return RedirectToAction("Index");
        }

        // 3. GİRİŞ YAPMA METODU (POST)
        [HttpPost]
        public async Task<IActionResult> Login(string email, string password, bool rememberMe)
        {
            var kriptoluSifre = SifreleSHA256(password);
            var user = _context.Kullanicilar.FirstOrDefault(x => x.Email == email && x.SifreHash == kriptoluSifre);

            if (user == null)
            {
                TempData["Hata"] = "E-posta veya şifre hatalı!";
                return RedirectToAction("Index");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.AdSoyad),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Rol),
                new Claim("KullaniciID", user.KullaniciID.ToString()),
                // PROFİL RESMİNİ DE ÇEREZLERE EKLİYORUZ (Header'da göstermek için)
                new Claim("ProfilResmi", user.ProfilResimYolu ?? "/site/img/default-user.png")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties { IsPersistent = rememberMe };

            if (rememberMe)
            {
                authProperties.ExpiresUtc = DateTimeOffset.UtcNow.AddDays(1);
            }

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            if (user.Rol == "Admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            else
            {
                return RedirectToAction("Index", "KulHome");
            }
        }

        // 4. ÇIKIŞ YAPMA METODU
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Auth");
        }

        // ŞİFRE KRİPTOLAMA (HASH)
        private string SifreleSHA256(string metin)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(metin));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        // 5. ŞİFREMİ UNUTTUM (GET)
        [HttpGet]
        public IActionResult SifremiUnuttum()
        {
            return View();
        }

        // 6. ŞİFREMİ UNUTTUM (POST)
        [HttpPost]
        public IActionResult SifremiUnuttum(string email)
        {
            var user = _context.Kullanicilar.FirstOrDefault(x => x.Email == email);
            if (user == null)
            {
                TempData["Hata"] = "Bu e-posta adresi sistemimizde kayıtlı değil.";
                return RedirectToAction("SifremiUnuttum");
            }

            string resetToken = Guid.NewGuid().ToString();
            user.SifreSifirlamaKodu = resetToken;
            user.SifreSifirlamaSuresi = DateTime.Now.AddHours(1);
            _context.SaveChanges();

            string resetLink = Url.Action("SifreYenile", "Auth", new { token = resetToken }, Request.Scheme);
            string mailSonucu = MailGonder(user.Email, resetLink);

            if (mailSonucu == "OK")
            {
                TempData["Basari"] = "Şifre sıfırlama bağlantısı e-posta adresinize gönderildi.";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["Hata"] = "Mail Hatası: " + mailSonucu;
                return RedirectToAction("SifremiUnuttum");
            }
        }

        // 7. MAİL GÖNDERME
        private string MailGonder(string aliciEmail, string resetLink)
        {
            try
            {
                string gondericiMail = "busramstnpc1@gmail.com";
                string gondericiSifre = "tydldkweqywetbdo"; // GÜVENLİK İÇİN SİLDİM, KENDİN YAZMALISIN!

                SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
                smtpClient.UseDefaultCredentials = false;
                smtpClient.Credentials = new NetworkCredential(gondericiMail, gondericiSifre);
                smtpClient.EnableSsl = true;

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(gondericiMail, "HukukSistemi Güvenlik");
                mail.To.Add(aliciEmail);
                mail.Subject = "Şifre Sıfırlama Talebi";
                mail.IsBodyHtml = true;
                mail.Body = $@"
                    <div style='font-family: Arial; padding: 20px; border: 1px solid #ddd; border-radius: 5px;'>
                        <h2 style='color: #333;'>Şifre Sıfırlama Talebi</h2>
                        <p>Merhaba, hesabınızın şifresini sıfırlamak için bir talepte bulundunuz.</p>
                        <p>Aşağıdaki butona tıklayarak yeni şifrenizi belirleyebilirsiniz (Bu bağlantı 1 saat geçerlidir):</p>
                        <a href='{resetLink}' style='display: inline-block; padding: 10px 20px; background-color: #f1b317; color: #000; text-decoration: none; font-weight: bold; border-radius: 5px; margin-top: 15px;'>Şifremi Yenile</a>
                    </div>";

                smtpClient.Send(mail);
                return "OK";
            }
            catch (Exception ex)
            {
                return ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            }
        }

        // 8. ŞİFRE YENİLEME EKRANI (GET)
        [HttpGet]
        public IActionResult SifreYenile(string token)
        {
            if (string.IsNullOrEmpty(token)) return RedirectToAction("Index");
            ViewBag.Token = token;
            return View();
        }

        // 9. ŞİFRE YENİLEME İŞLEMİ (POST)
        [HttpPost]
        public IActionResult SifreYenile(string token, string yeniSifre, string sifreTekrar)
        {
            if (yeniSifre != sifreTekrar)
            {
                TempData["Hata"] = "Şifreler uyuşmuyor!";
                return RedirectToAction("SifreYenile", new { token = token });
            }

            if (yeniSifre.Length < 8 || !yeniSifre.Any(char.IsDigit) || yeniSifre.All(char.IsLetterOrDigit))
            {
                TempData["Hata"] = "Şifreniz en az 8 karakter olmalı, 1 rakam ve 1 özel karakter içermelidir.";
                return RedirectToAction("SifreYenile", new { token = token });
            }

            var user = _context.Kullanicilar.FirstOrDefault(x => x.SifreSifirlamaKodu == token && x.SifreSifirlamaSuresi > DateTime.Now);

            if (user == null)
            {
                TempData["Hata"] = "Bu sıfırlama bağlantısı geçersiz veya süresi dolmuş!";
                return RedirectToAction("Index");
            }

            user.SifreHash = SifreleSHA256(yeniSifre);
            user.SifreSifirlamaKodu = null;
            user.SifreSifirlamaSuresi = null;
            _context.SaveChanges();

            TempData["Basari"] = "Şifreniz başarıyla güncellendi! Yeni şifrenizle giriş yapabilirsiniz.";
            return RedirectToAction("Index");
        }
    }
}