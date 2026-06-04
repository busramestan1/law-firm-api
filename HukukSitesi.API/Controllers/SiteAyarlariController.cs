using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiteAyarlariController : ControllerBase
    {
        private readonly HukukContext _context;

        public SiteAyarlariController(HukukContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<SiteAyarlari>> GetAyarlar()
        {
            // Zaten tek bir satır ayar olur, onu çekelim
            var ayar = await _context.SiteAyarlari.FirstOrDefaultAsync();
            if (ayar == null)
            {
                // Hiç ayar yoksa boş bir tane dönelim hata vermesin
                return new SiteAyarlari();
            }
            return ayar;
        }

        [HttpPost]
        public async Task<IActionResult> Guncelle(SiteAyarlari ayarlar)
        {
            var mevcut = await _context.SiteAyarlari.FirstOrDefaultAsync();

            if (mevcut == null)
            {
                // Yoksa yeni ekle
                _context.SiteAyarlari.Add(ayarlar);
            }
            else
            {
                // Varsa güncelle
                mevcut.SiteBaslik = ayarlar.SiteBaslik;
                mevcut.Telefon = ayarlar.Telefon;
                mevcut.Email = ayarlar.Email;
                mevcut.Adres = ayarlar.Adres;
                mevcut.FooterMetni = ayarlar.FooterMetni;
                // Logo güncelleme mantığı dosya yükleme ile birleşecek
            }

            await _context.SaveChangesAsync();
            return Ok(ayarlar);
        }
    }
}