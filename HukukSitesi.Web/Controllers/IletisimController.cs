using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace HukukSitesi.Web.Controllers
{
    public class IletisimController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public IletisimController()
        {
            _httpClient = new HttpClient();
        }

        // 1. GELEN KUTUSU (Sadece 'Gelen' mesajlar)
        public async Task<IActionResult> Index()
        {
            List<IletisimViewModel> mesajlar = new List<IletisimViewModel>();
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Iletisim");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var hepsi = JsonConvert.DeserializeObject<List<IletisimViewModel>>(jsonString);
                // Sadece gelenleri filtrele ve tarihe göre yeniler üstte olsun
                mesajlar = hepsi.Where(x => x.MesajYonu == "Gelen" || string.IsNullOrEmpty(x.MesajYonu))
                                .OrderByDescending(x => x.KayitTarihi).ToList();
            }
            return View(mesajlar);
        }

        // 2. GİDEN KUTUSU (Sadece 'Giden' mesajlar)
        public async Task<IActionResult> Giden()
        {
            List<IletisimViewModel> mesajlar = new List<IletisimViewModel>();
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Iletisim");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var hepsi = JsonConvert.DeserializeObject<List<IletisimViewModel>>(jsonString);
                mesajlar = hepsi.Where(x => x.MesajYonu == "Giden")
                                .OrderByDescending(x => x.KayitTarihi).ToList();
            }
            return View(mesajlar);
        }

        // 3. MESAJ OKUMA DETAY SAYFASI
        public async Task<IActionResult> Oku(int id)
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Iletisim/" + id);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var mesaj = JsonConvert.DeserializeObject<IletisimViewModel>(jsonString);

                // Eğer mesaj okunmamışsa, okundu olarak işaretle
                if (!mesaj.OkunduMu && mesaj.MesajYonu != "Giden")
                {
                    await _httpClient.PutAsync(_apiBaseUrl + $"Iletisim/{id}/okundu", null);
                }

                return View(mesaj);
            }
            return RedirectToAction("Index");
        }

        // 4. CEVAP YAZMA (YENİ MESAJ GÖNDERME) - Şimdilik DB'ye Giden olarak kaydeder
        [HttpPost]
        public async Task<IActionResult> Cevapla(IletisimViewModel model)
        {
            model.MesajYonu = "Giden";
            model.OkunduMu = true; // Biz gönderdiğimiz için okundu sayılır
            model.KayitTarihi = DateTime.Now;

            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");
            await _httpClient.PostAsync(_apiBaseUrl + "Iletisim", stringContent);

            // Başarıyla gönderildiğine dair Giden Kutusuna yönlendir
            return RedirectToAction("Giden");
        }

        // 5. SİLME
        public async Task<IActionResult> Sil(int id)
        {
            await _httpClient.DeleteAsync(_apiBaseUrl + "Iletisim/" + id);
            // Gelenden mi Gidenden mi sildiğimizi tam bilemeyeceğimiz için şimdilik Index'e atalım
            return RedirectToAction("Index");
        }
    }
}