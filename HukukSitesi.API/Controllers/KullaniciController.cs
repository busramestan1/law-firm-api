using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KullaniciController : ControllerBase
    {
        private readonly HukukContext _context;
        private readonly IWebHostEnvironment _environment; // Dosya işlemleri için gerekli

        public KullaniciController(HukukContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        // 1. TÜM KULLANICILARI GETİR
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Kullanici>>> GetKullanicilar()
        {
            return await _context.Kullanicilar.ToListAsync();
        }

        // 2. TEK KULLANICI GETİR
        [HttpGet("{id}")]
        public async Task<ActionResult<Kullanici>> GetKullanici(int id)
        {
            var user = await _context.Kullanicilar.FindAsync(id);
            if (user == null) return NotFound();
            return user;
        }

        // 3. YENİ KULLANICI EKLE (RESİM YÜKLEME DESTEKLİ)
        [HttpPost]
        public async Task<ActionResult<Kullanici>> PostKullanici([FromForm] Kullanici kullanici, IFormFile? ProfilResimDosyasi)
        {
            // Eğer resim gönderildiyse
            if (ProfilResimDosyasi != null)
            {
                // Benzersiz dosya adı oluştur
                string dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(ProfilResimDosyasi.FileName);

                // Kayıt yolunu belirle (wwwroot/uploads/profiles)
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads/profiles");

                // Klasör yoksa oluştur
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string tamYol = Path.Combine(uploadsFolder, dosyaAdi);

                // Dosyayı kaydet
                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await ProfilResimDosyasi.CopyToAsync(stream);
                }

                // Veritabanına kaydedilecek yol (Web tarafında img src="..." içine yazılacak kısım)
                // Not: API ve Web aynı sunucudaysa relative path yeterlidir.
                // Farklı portlardaysa tam URL gerekebilir (örn: https://localhost:7249/...)
                kullanici.ProfilResimYolu = "https://localhost:7249/uploads/profiles/" + dosyaAdi;
            }

            kullanici.OlusturmaTarihi = DateTime.Now;

            _context.Kullanicilar.Add(kullanici);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetKullanici), new { id = kullanici.KullaniciID }, kullanici);
        }

        // 4. GÜNCELLE (RESİM YÜKLEME VE ESKİ RESMİ SİLME DESTEKLİ)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutKullanici(int id, [FromForm] Kullanici kullanici, IFormFile? ProfilResimDosyasi)
        {
            if (id != kullanici.KullaniciID) return BadRequest();

            var mevcut = await _context.Kullanicilar.FindAsync(id);
            if (mevcut == null) return NotFound();

            // --- RESİM GÜNCELLEME İŞLEMİ ---
            if (ProfilResimDosyasi != null)
            {
                // 1. Eski resmi sil (Çöp dosya birikmesin)
                if (!string.IsNullOrEmpty(mevcut.ProfilResimYolu))
                {
                    // URL'den dosya adını ayıkla
                    string eskiDosyaAdi = Path.GetFileName(mevcut.ProfilResimYolu);
                    string eskiYol = Path.Combine(_environment.WebRootPath, "uploads/profiles", eskiDosyaAdi);

                    if (System.IO.File.Exists(eskiYol))
                    {
                        System.IO.File.Delete(eskiYol);
                    }
                }

                // 2. Yeni resmi kaydet
                string dosyaAdi = Guid.NewGuid().ToString() + Path.GetExtension(ProfilResimDosyasi.FileName);
                string uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads/profiles");

                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                string tamYol = Path.Combine(uploadsFolder, dosyaAdi);

                using (var stream = new FileStream(tamYol, FileMode.Create))
                {
                    await ProfilResimDosyasi.CopyToAsync(stream);
                }

                mevcut.ProfilResimYolu = "https://localhost:7249/uploads/profiles/" + dosyaAdi;
            }
            // --------------------------------

            // Diğer bilgileri güncelle
            mevcut.AdSoyad = kullanici.AdSoyad;
            mevcut.Email = kullanici.Email;
            mevcut.Rol = kullanici.Rol;
            mevcut.Telefon = kullanici.Telefon;
            mevcut.Sehir = kullanici.Sehir;

            // Şifre boş gelmediyse güncelle
            if (!string.IsNullOrEmpty(kullanici.SifreHash))
            {
                mevcut.SifreHash = kullanici.SifreHash;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!KullaniciExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // 5. SİL (RESMİ DE SİLER)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKullanici(int id)
        {
            var user = await _context.Kullanicilar.FindAsync(id);
            if (user == null) return NotFound();

            // Kullanıcı silinirken profil resmini de klasörden silelim
            if (!string.IsNullOrEmpty(user.ProfilResimYolu))
            {
                string dosyaAdi = Path.GetFileName(user.ProfilResimYolu);
                string tamYol = Path.Combine(_environment.WebRootPath, "uploads/profiles", dosyaAdi);
                if (System.IO.File.Exists(tamYol))
                {
                    System.IO.File.Delete(tamYol);
                }
            }

            _context.Kullanicilar.Remove(user);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool KullaniciExists(int id)
        {
            return _context.Kullanicilar.Any(e => e.KullaniciID == id);
        }
    }
}