using HukukSitesi.API.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;


namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly HukukContext _context;

        public DashboardController(HukukContext context)
        {
            _context = context;
        }

        [HttpGet("ozet")]
        public async Task<IActionResult> GetOzetBilgiler()
        {
            // 1. DÖVİZ KURLARI (Daha Güçlü Yöntem)
            string dolar = "0", euro = "0";
            try
            {
                string tcmbUrl = "https://www.tcmb.gov.tr/kurlar/today.xml";

                using (var client = new HttpClient())
                {
                    // Tarayıcı gibi görünmek için User-Agent ekliyoruz (Engellemeyi aşar)
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");

                    // Veriyi string olarak çekip XML'e çeviriyoruz
                    var xmlString = await client.GetStringAsync(tcmbUrl);
                    XDocument xmlVerisi = XDocument.Parse(xmlString);

                    dolar = xmlVerisi.Descendants("Currency")
                        .FirstOrDefault(x => x.Attribute("Kod")?.Value == "USD")
                        ?.Element("ForexSelling")?.Value ?? "0";

                    euro = xmlVerisi.Descendants("Currency")
                        .FirstOrDefault(x => x.Attribute("Kod")?.Value == "EUR")
                        ?.Element("ForexSelling")?.Value ?? "0";
                }
            }
            catch (Exception ex)
            {
                // Hata olursa konsola yazsın ama sistemi durdurmasın
                Console.WriteLine("Döviz Hatası: " + ex.Message);
                dolar = "Hata";
                euro = "Hata";
            }

            // 2. SON HAREKETLER (Aynı Mantık)
            var sonHareketler = new List<dynamic>();

            var makaleler = await _context.Makaleler.OrderByDescending(x => x.YayinTarihi).Take(3).ToListAsync();
            foreach (var m in makaleler)
                sonHareketler.Add(new { Mesaj = $"'{m.Baslik}' makalesi yayınlandı.", Tur = "Makale", Renk = "success", Tarih = m.YayinTarihi });

            var mesajlar = await _context.IletisimMesajlari.OrderByDescending(x => x.KayitTarihi).Take(3).ToListAsync();
            foreach (var m in mesajlar)
                sonHareketler.Add(new { Mesaj = $"{m.AdSoyad} yeni bir mesaj gönderdi.", Tur = "Mesaj", Renk = "warning", Tarih = m.KayitTarihi });

            var avukatlar = await _context.Avukatlar.OrderByDescending(x => x.AvukatID).Take(2).ToListAsync();
            foreach (var a in avukatlar)
                sonHareketler.Add(new { Mesaj = $"{a.AdSoyad} kadroya eklendi.", Tur = "Avukat", Renk = "danger", Tarih = DateTime.Now });

            var siraliHareketler = sonHareketler.OrderByDescending(x => x.Tarih).Take(5).ToList();
            // --- GRAFİK İÇİN SON 7 GÜNÜN HESAPLANMASI ---
            var son7Gun = Enumerable.Range(0, 7).Select(i => DateTime.Today.AddDays(-i)).OrderBy(d => d).ToList();
            var dbGrafik = await _context.ZiyaretciIstatistikleri
                                .Where(x => x.Tarih >= DateTime.Today.AddDays(-7)).ToListAsync();

            var etiketler = new List<string>();
            var sayilar = new List<int>();

            foreach (var gun in son7Gun)
            {
                etiketler.Add(gun.ToString("dd MMM")); // Örn: 19 Şub
                var oGunkuVeri = dbGrafik.FirstOrDefault(x => x.Tarih.Date == gun.Date);
                sayilar.Add(oGunkuVeri != null ? oGunkuVeri.ZiyaretSayisi : 0); // O gün veri yoksa 0 gönder
            }
            // ---------------------------------------------
            // 3. ÇIKTI
            var ozet = new
            {
                GrafikEtiketleri = etiketler,
                GrafikSayilari = sayilar,
                ToplamHizmet = await _context.Hizmetler.CountAsync(),
                ToplamAvukat = await _context.Avukatlar.CountAsync(),
                OkunmamisMesaj = await _context.IletisimMesajlari.CountAsync(x => !x.OkunduMu),
                ToplamMakale = await _context.Makaleler.CountAsync(),

                Dolar = dolar,
                Euro = euro,

                SonMakaleler = await _context.Makaleler.OrderByDescending(x => x.YayinTarihi).Take(5).ToListAsync(),
                SonHareketler = siraliHareketler
            };

            return Ok(ozet);
        }
        [HttpGet("bildirimler")]
        public async Task<IActionResult> GetBildirimler()
        {
            var bildirimler = new List<dynamic>();

            // 1. Okunmamış son 5 mesajı al
            var mesajlar = await _context.IletisimMesajlari
                .Where(x => !x.OkunduMu && x.MesajYonu != "Giden")
                .OrderByDescending(x => x.KayitTarihi).Take(5).ToListAsync();

            foreach (var m in mesajlar)
            {
                bildirimler.Add(new
                {
                    Baslik = $"{m.AdSoyad} mesaj gönderdi",
                    Ikon = "fas fa-envelope",
                    Renk = "text-warning",
                    Tarih = m.KayitTarihi,
                    Link = $"/Iletisim/Oku/{m.IletisimMesajiID}"
                });
            }

            // 2. Son yayınlanan 5 makaleyi al
            var makaleler = await _context.Makaleler
                .OrderByDescending(x => x.YayinTarihi).Take(5).ToListAsync();

            foreach (var m in makaleler)
            {
                bildirimler.Add(new
                {
                    Baslik = $"Yeni İçerik: {m.Baslik}",
                    Ikon = "fas fa-pen",
                    Renk = "text-success",
                    Tarih = m.YayinTarihi,
                    Link = $"/Makale/Guncelle/{m.MakaleID}"
                });
            }

            // Hepsini tarihe göre sırala ve en güncel 7 tanesini al
            var siraliBildirimler = bildirimler.OrderByDescending(x => x.Tarih).Take(7).ToList();

            return Ok(siraliBildirimler);
        }
        [HttpGet("tumbildirimler")]
        public async Task<IActionResult> GetTumBildirimler()
        {
            var bildirimler = new List<dynamic>();

            // 1. Tüm Mesajlar (Gelen ve Giden - Son 30 adet)
            var mesajlar = await _context.IletisimMesajlari
                .OrderByDescending(x => x.KayitTarihi).Take(30).ToListAsync();

            foreach (var m in mesajlar)
            {
                var ikon = m.MesajYonu == "Giden" ? "fas fa-paper-plane bg-info" : "fas fa-envelope bg-warning";
                var baslik = m.MesajYonu == "Giden" ? $"Cevap Gönderildi: {m.AdSoyad}" : $"Yeni Mesaj: {m.AdSoyad}";

                bildirimler.Add(new
                {
                    Baslik = baslik,
                    Ikon = ikon,
                    Renk = "", // Rengi arka plan olarak ikona verdik
                    Tarih = m.KayitTarihi,
                    Link = $"/Iletisim/Oku/{m.IletisimMesajiID}"
                });
            }

            // 2. Makaleler (Son 20 adet)
            var makaleler = await _context.Makaleler
                .OrderByDescending(x => x.YayinTarihi).Take(20).ToListAsync();

            foreach (var m in makaleler)
            {
                bildirimler.Add(new
                {
                    Baslik = $"Makale Yayınlandı: {m.Baslik}",
                    Ikon = "fas fa-pen bg-success",
                    Renk = "",
                    Tarih = m.YayinTarihi,
                    Link = $"/Makale/Guncelle/{m.MakaleID}"
                });
            }

            // Hepsini tarihe göre sırala (En yeni en üstte)
            var siraliBildirimler = bildirimler.OrderByDescending(x => x.Tarih).ToList();

            return Ok(siraliBildirimler);
        }
    }
}