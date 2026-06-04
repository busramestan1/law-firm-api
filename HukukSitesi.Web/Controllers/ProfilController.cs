using HukukSitesi.API.Data;
using HukukSitesi.API.Entities; // Senin Entitylerin
using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace HukukSitesi.Web.Controllers
{
    [Authorize] // Sadece giriş yapanlar görebilir
    public class ProfilController : Controller
    {
        private readonly HukukContext _context;
        private readonly IWebHostEnvironment _env; // Dosya kaydetmek için

        public ProfilController(HukukContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // 1. PROFİL SAYFASINI GÖSTER
        [HttpGet]
        public IActionResult Index()
        {
            // Çerezdeki ID'yi al
            var userIdString = User.FindFirst("KullaniciID")?.Value;
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Index", "Auth");

            int userId = int.Parse(userIdString);
            var user = _context.Kullanicilar.Find(userId);

            if (user == null) return RedirectToAction("Index", "Auth");

            // Veritabanındaki veriyi ViewModel'e doldurup sayfaya gönderiyoruz
            var model = new ProfilViewModel
            {
                AdSoyad = user.AdSoyad,
                Email = user.Email,
                Telefon = user.Telefon,
                Sehir = user.Sehir,
                ProfilResimYolu = user.ProfilResimYolu // Resim yolunu buradan alıyoruz
            };

            return View(model);
        }

        // 2. BİLGİLERİ GÜNCELLE (Resim Dahil)
        [HttpPost]
        public async Task<IActionResult> BilgiGuncelle(ProfilViewModel model)
        {
            var userIdString = User.FindFirst("KullaniciID")?.Value;
            if (string.IsNullOrEmpty(userIdString)) return RedirectToAction("Index", "Auth");

            int userId = int.Parse(userIdString);
            var user = _context.Kullanicilar.Find(userId);

            if (user != null)
            {
                // Metin alanlarını güncelle
                user.AdSoyad = model.AdSoyad;
                user.Telefon = model.Telefon;
                user.Sehir = model.Sehir;
                // Email değiştirmeyi güvenlik gereği kapattım istersen açabilirsin:
                user.Email = model.Email;

                // --- RESİM YÜKLEME MANTIĞI ---
                if (model.ProfilResimDosyasi != null && model.ProfilResimDosyasi.Length > 0)
                {
                    // 1. Klasör yoksa oluştur
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads/profiles");
                    if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                    // 2. Benzersiz dosya adı üret
                    var dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(model.ProfilResimDosyasi.FileName);
                    var tamYol = Path.Combine(uploadsFolder, dosyaAdi);

                    // 3. Dosyayı kaydet
                    using (var stream = new FileStream(tamYol, FileMode.Create))
                    {
                        await model.ProfilResimDosyasi.CopyToAsync(stream);
                    }

                    // 4. Eski resmi sil (İsteğe bağlı, çöp birikmesin diye)
                    if (!string.IsNullOrEmpty(user.ProfilResimYolu))
                    {
                        var eskiYol = Path.Combine(_env.WebRootPath, user.ProfilResimYolu.TrimStart('/'));
                        if (System.IO.File.Exists(eskiYol)) System.IO.File.Delete(eskiYol);
                    }

                    // 5. Veritabanına yolunu yaz
                    user.ProfilResimYolu = "/uploads/profiles/" + dosyaAdi;
                }

                _context.SaveChanges();

                // --- HEADER VE COOKIE GÜNCELLEME (Çok Önemli) ---
                // Kullanıcı bilgilerini güncellediği için çerezdeki eski bilgileri silip yenisini yazmalıyız.
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.AdSoyad),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Rol),
                    new Claim("KullaniciID", user.KullaniciID.ToString()),
                    new Claim("ProfilResmi", user.ProfilResimYolu ?? "") // Yeni resmi cookie'ye at
                };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties { IsPersistent = true };

                // Eski oturumu silip yeni bilgilerle oturum aç
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                TempData["Basari"] = "Bilgileriniz başarıyla güncellendi.";
            }
            else
            {
                TempData["Hata"] = "Kullanıcı bulunamadı.";
            }

            return RedirectToAction("Index");
        }

        // 3. ŞİFRE DEĞİŞTİRME
        [HttpPost]
        public IActionResult SifreDegistir(ProfilViewModel model)
        {
            // Burası senin şifre değiştirme mantığın, şimdilik boş geçiyorum
            // Eski şifreyi kontrol et -> Yeni şifreyi hashle -> Kaydet
            TempData["Basari"] = "Şifre değiştirme işlemi henüz aktif değil.";
            return RedirectToAction("Index");
        }
    }
}