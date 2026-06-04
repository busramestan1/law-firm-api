using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;

namespace HukukSitesi.Web.Controllers
{
    // [Authorize]
    public class KulHomeController : Controller
    {
        // 1. Veritabanı ve API değişkenlerini tanımlıyoruz
        private readonly HukukContext _context;
        private readonly string _apiBaseUrl = "https://localhost:7249/"; // Kendi API portun
        private readonly HttpClient _httpClient;

        // 2. TEK VE BİRLEŞTİRİLMİŞ CONSTRUCTOR (Başlangıç Metodu)
        // Sistem artık kafası karışmadan direkt burayı çalıştıracak
        public KulHomeController(HukukContext context)
        {
            _context = context; // Veritabanını bağlar
            _httpClient = new HttpClient(); // API motorunu çalıştırır
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.KullaniciAdi = User.Identity.Name;

            var model = new KulHomeViewModel();

            // 1. API'den Hizmetleri Çek
            var responseHizmet = await _httpClient.GetAsync(_apiBaseUrl + "api/Hizmet");
            if (responseHizmet.IsSuccessStatusCode)
            {
                var jsonString = await responseHizmet.Content.ReadAsStringAsync();
                var tumHizmetler = JsonConvert.DeserializeObject<List<HizmetViewModel>>(jsonString);

                // Sadece son eklenen 4 hizmeti (veya ID'si en büyükleri) alıyoruz
                model.Hizmetler = tumHizmetler.OrderByDescending(x => x.HizmetID).Take(4).ToList();
            }

            // 2. API'den Makaleleri Çek
            var responseMakale = await _httpClient.GetAsync(_apiBaseUrl + "api/Makale");
            if (responseMakale.IsSuccessStatusCode)
            {
                var jsonString = await responseMakale.Content.ReadAsStringAsync();
                var tumMakaleler = JsonConvert.DeserializeObject<List<MakaleViewModel>>(jsonString);

                // Sadece son eklenen 3 makaleyi alıyoruz
                model.Makaleler = tumMakaleler.OrderByDescending(x => x.MakaleID).Take(3).ToList();
            }

            // Doldurduğumuz modeli sayfaya gönderiyoruz
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Hakkimizda(int sayfa = 1)
        {
            int sayfaBasinaKayit = 4; // Bir sayfada en fazla 4 avukat görünsün
            var model = new HakkimizdaViewModel();
            model.CurrentPage = sayfa;

            // API'den Tüm Avukatları Çek
            var response = await _httpClient.GetAsync(_apiBaseUrl + "api/Avukat");
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var tumAvukatlar = JsonConvert.DeserializeObject<List<AvukatViewModel>>(jsonString);

                // Kaç sayfa olacağını hesaplıyoruz (Örn: 10 avukat varsa 10/4 = 3 sayfa)
                model.TotalPages = (int)Math.Ceiling(tumAvukatlar.Count / (double)sayfaBasinaKayit);

                // SKIP ve TAKE mantığı ile sadece o sayfanın avukatlarını alıyoruz
                model.Avukatlar = tumAvukatlar
                    .OrderByDescending(x => x.AvukatID)
                    .Skip((sayfa - 1) * sayfaBasinaKayit)
                    .Take(sayfaBasinaKayit)
                    .ToList();
            }

            return View(model);
        }
        [HttpGet]
        public IActionResult Yasal(string sayfa = "kullanim-kosullari")
        {
            // Hangi linke tıklandıysa ViewBag ile View'a gönderiyoruz
            ViewBag.AktifSayfa = sayfa;
            return View();
        }

        // 1. GERÇEK HİZMETLER LİSTESİ VE SAYFALAMA
        [HttpGet]
        public IActionResult Hizmetlerimiz(int sayfa = 1)
        {
            int sayfaBasinaKayit = 6;
            var model = new HizmetlerSayfasiViewModel();
            model.CurrentPage = sayfa;

            // 1. Veritabanından toplam hizmet sayısını alıyoruz (Kaç sayfa olacağını bulmak için)
            int toplamKayit = _context.Hizmetler.Count();
            model.TotalPages = (int)Math.Ceiling(toplamKayit / (double)sayfaBasinaKayit);

            // 2. SKIP (Atla) ve TAKE (Al) mantığıyla sadece o sayfanın 6 kaydını çekiyoruz
            var dbHizmetler = _context.Hizmetler
                                      .OrderByDescending(x => x.HizmetID) // En son eklenen en üstte çıksın
                                      .Skip((sayfa - 1) * sayfaBasinaKayit)
                                      .Take(sayfaBasinaKayit)
                                      .ToList();

            // 3. Veritabanından gelen veriyi ViewModel'imize aktarıyoruz
            model.Hizmetler = dbHizmetler.Select(x => new HizmetViewModel
            {
                HizmetID = x.HizmetID,
                Baslik = x.Baslik,
                Aciklama = x.Aciklama, // Veya Özet sütunun varsa o
                KapakResimUrl = x.KapakResimUrl // Veritabanındaki resim sütununun adı neyse onu yaz (Örn: ResimUrl)
            }).ToList();

            return View(model);
        }

        // 2. GERÇEK HİZMET DETAY SAYFASI
        [HttpGet]
        public IActionResult HizmetDetay(int id)
        {
            // Tıklanan ID'ye göre veritabanından o hizmetin tüm detaylarını bul
            var hizmet = _context.Hizmetler.FirstOrDefault(x => x.HizmetID == id);

            // Eğer URL'ye rastgele bir ID yazılırsa ve bulunamazsa, listeye geri at
            if (hizmet == null)
            {
                return RedirectToAction("Hizmetlerimiz");
            }

            // Veriyi Detay sayfasına gönderilmek üzere hazırlıyoruz
            var model = new HizmetViewModel
            {
                HizmetID = hizmet.HizmetID,
                Baslik = hizmet.Baslik,
                Aciklama = hizmet.Aciklama, // Veritabanındaki uzun HTML içerik kısmı
                KapakResimUrl = hizmet.KapakResimUrl
            };

            return View(model);
        }

        // 3. GERÇEK BLOG / MAKALE LİSTESİ
        [HttpGet]
        public IActionResult Makaleler(int sayfa = 1)
        {
            int sayfaBasinaKayit = 7; // 1 tanesi büyük manşet olacak, 6 tanesi altta 3'lü grid olacak (Toplam 7)
            var model = new MakalelerSayfasiViewModel();
            model.CurrentPage = sayfa;

            int toplamKayit = _context.Makaleler.Count();
            model.TotalPages = (int)Math.Ceiling(toplamKayit / (double)sayfaBasinaKayit);

            var dbMakaleler = _context.Makaleler
                                      .OrderByDescending(x => x.YayinTarihi) // En yeni makale en üstte
                                      .Skip((sayfa - 1) * sayfaBasinaKayit)
                                      .Take(sayfaBasinaKayit)
                                      .ToList();

            model.Makaleler = dbMakaleler.Select(x => new MakaleViewModel
            {
                MakaleID = x.MakaleID,
                Baslik = x.Baslik,
                Ozet = x.Ozet,
                Icerik = x.Icerik,
                ResimUrl = x.ResimUrl,
                YayinTarihi = x.YayinTarihi
            }).ToList();

            return View(model);
        }

        // 4. GERÇEK MAKALE DETAY SAYFASI
        [HttpGet]
        public IActionResult MakaleDetay(int id)
        {
            var makale = _context.Makaleler.FirstOrDefault(x => x.MakaleID == id);

            if (makale == null)
            {
                return RedirectToAction("Makaleler");
            }

            var model = new MakaleViewModel
            {
                MakaleID = makale.MakaleID,
                Baslik = makale.Baslik,
                Ozet = makale.Ozet,
                Icerik = makale.Icerik,
                ResimUrl = makale.ResimUrl,
                YayinTarihi = makale.YayinTarihi
            };

            return View(model);
        }

        // 5. İLETİŞİM SAYFASINI AÇAN METOT (GET)
        [HttpGet]
        public IActionResult Iletisim()
        {
            return View();
        }

        // 6. İLETİŞİM FORMUNU VERİTABANINA KAYDEDEN METOT (POST)
        [HttpPost]
        public IActionResult IletisimGonder(string adSoyad, string email, string telefon, string konu, string mesaj)
        {
            try
            {
                // Veritabanında "Telefon" sütunu olmadığı için, numarayı mesajın sonuna şık bir şekilde ekliyoruz.
                string tamMesaj = mesaj;
                if (!string.IsNullOrEmpty(telefon))
                {
                    tamMesaj += $"\n\n--- İletişim Numarası: {telefon} ---";
                }

                // Senin SQL tablonla birebir eşleşen model yapısı
                var yeniMesaj = new IletisimMesaji
                {
                    AdSoyad = adSoyad,
                    Email = email,
                    Konu = konu,
                    MesajMetni = tamMesaj,       // Sütun adı düzeltildi ve telefon eklendi
                    KayitTarihi = DateTime.Now,  // Sütun adı düzeltildi
                    OkunduMu = false,            // Yeni mesaj olduğu için okunmadı
                    MesajYonu = "Gelen"          // Siteden geldiğini belirtmek için
                };

                _context.IletisimMesajlari.Add(yeniMesaj);
                _context.SaveChanges();

                TempData["Basari"] = "Mesajınız başarıyla iletildi. En kısa sürede size dönüş yapacağız.";
            }
            catch (Exception)
            {
                TempData["Hata"] = "Mesaj gönderilirken bir hata oluştu. Lütfen tüm alanları eksiksiz doldurduğunuzdan emin olun.";
            }

            return RedirectToAction("Iletisim");
        }


    }
}