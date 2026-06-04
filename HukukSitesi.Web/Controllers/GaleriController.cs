using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HukukSitesi.Web.Controllers
{
    public class GaleriController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public GaleriController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var galeriListesi = new List<GaleriItemViewModel>();

            // 1. Hizmet Resimlerini Çek
            var resHizmet = await _httpClient.GetAsync(_apiBaseUrl + "Hizmet");
            if (resHizmet.IsSuccessStatusCode)
            {
                var data = JsonConvert.DeserializeObject<List<HizmetViewModel>>(await resHizmet.Content.ReadAsStringAsync());
                foreach (var item in data.Where(x => !string.IsNullOrEmpty(x.KapakResimUrl)))
                {
                    // ItemID ve ControllerAdi EKLENDİ
                    galeriListesi.Add(new GaleriItemViewModel { ItemID = item.HizmetID, ControllerAdi = "Hizmet", Url = item.KapakResimUrl, Baslik = item.Baslik, Kategori = "Hizmet" });
                }
            }

            // 2. Avukat Resimlerini Çek
            var resAvukat = await _httpClient.GetAsync(_apiBaseUrl + "Avukat");
            if (resAvukat.IsSuccessStatusCode)
            {
                var data = JsonConvert.DeserializeObject<List<AvukatViewModel>>(await resAvukat.Content.ReadAsStringAsync());
                foreach (var item in data.Where(x => !string.IsNullOrEmpty(x.ResimUrl)))
                {
                    // ItemID ve ControllerAdi EKLENDİ
                    galeriListesi.Add(new GaleriItemViewModel { ItemID = item.AvukatID, ControllerAdi = "Avukat", Url = item.ResimUrl, Baslik = item.AdSoyad, Kategori = "Avukat" });
                }
            }

            // 3. Makale (Blog) Resimlerini Çek
            var resMakale = await _httpClient.GetAsync(_apiBaseUrl + "Makale");
            if (resMakale.IsSuccessStatusCode)
            {
                var data = JsonConvert.DeserializeObject<List<MakaleViewModel>>(await resMakale.Content.ReadAsStringAsync());
                foreach (var item in data.Where(x => !string.IsNullOrEmpty(x.ResimUrl)))
                {
                    // ItemID ve ControllerAdi EKLENDİ (Link /Makale/Guncelle/.. olacak)
                    galeriListesi.Add(new GaleriItemViewModel { ItemID = item.MakaleID, ControllerAdi = "Makale", Url = item.ResimUrl, Baslik = item.Baslik, Kategori = "Blog" });
                }
            }

            return View(galeriListesi);
        }
    }
}