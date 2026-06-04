using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq; // JSON parslamak için gerekli
using System.Text;

namespace HukukSitesi.Web.Controllers
{
    public class AvukatController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public AvukatController()
        {
            _httpClient = new HttpClient();
        }

        // 1. LİSTELEME
        public async Task<IActionResult> Index()
        {
            List<AvukatViewModel> avukatlar = new List<AvukatViewModel>();
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Avukat");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                avukatlar = JsonConvert.DeserializeObject<List<AvukatViewModel>>(jsonString);
            }
            return View(avukatlar);
        }

        // 2. EKLEME SAYFASI
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // 3. EKLEME İŞLEMİ (Resimli)
        [HttpPost]
        public async Task<IActionResult> Ekle(AvukatViewModel model)
        {
            // A. Önce Resim Seçilmiş mi Bakalım
            if (model.ResimDosyasi != null)
            {
                // Resmi API'ye Gönderiyoruz
                using (var content = new MultipartFormDataContent())
                {
                    var fileStream = model.ResimDosyasi.OpenReadStream();
                    var fileContent = new StreamContent(fileStream);
                    content.Add(fileContent, "file", model.ResimDosyasi.FileName);

                    var uploadResponse = await _httpClient.PostAsync(_apiBaseUrl + "Dosya/yukle", content);

                    if (uploadResponse.IsSuccessStatusCode)
                    {
                        // API'den gelen resim URL'sini alıyoruz
                        var responseString = await uploadResponse.Content.ReadAsStringAsync();
                        var json = JObject.Parse(responseString);
                        model.ResimUrl = json["url"].ToString(); // URL'yi modele yaz
                    }
                }
            }

            // B. Şimdi Avukatı Kaydedelim (Resim URL'si ile birlikte)
            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiBaseUrl + "Avukat", stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // 4. SİLME İŞLEMİ
        public async Task<IActionResult> Sil(int id)
        {
            await _httpClient.DeleteAsync(_apiBaseUrl + "Avukat/" + id);
            return RedirectToAction("Index");
        }
        // 5. GÜNCELLEME SAYFASI (Verileri Getir)
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Avukat/" + id);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var model = JsonConvert.DeserializeObject<AvukatViewModel>(jsonString);
                return View(model);
            }

            return RedirectToAction("Index");
        }

        // 6. GÜNCELLEME İŞLEMİ (Kaydet)
        [HttpPost]
        public async Task<IActionResult> Guncelle(AvukatViewModel model)
        {
            // A. Eğer YENİ bir resim seçildiyse onu yükle ve URL'yi güncelle
            if (model.ResimDosyasi != null)
            {
                using (var content = new MultipartFormDataContent())
                {
                    var fileStream = model.ResimDosyasi.OpenReadStream();
                    var fileContent = new StreamContent(fileStream);
                    content.Add(fileContent, "file", model.ResimDosyasi.FileName);

                    var uploadResponse = await _httpClient.PostAsync(_apiBaseUrl + "Dosya/yukle", content);

                    if (uploadResponse.IsSuccessStatusCode)
                    {
                        var responseString = await uploadResponse.Content.ReadAsStringAsync();
                        var json = JObject.Parse(responseString);
                        model.ResimUrl = json["url"].ToString();
                    }
                }
            }
            // Eğer yeni resim seçilmediyse, model.ResimUrl zaten gizli input'tan eski haliyle geliyor.

            // B. Veriyi Güncelle (PUT İsteği)
            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(_apiBaseUrl + "Avukat/" + model.AvukatID, stringContent);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            return View(model);
        }
    }
}