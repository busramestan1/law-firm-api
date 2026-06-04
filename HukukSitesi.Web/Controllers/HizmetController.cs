using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using Newtonsoft.Json.Linq;

namespace HukukSitesi.Web.Controllers
{
    public class HizmetController : Controller
    {
        // Kendi API adresini buraya yaz (Sonundaki / işaretine dikkat)
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public HizmetController()
        {
            _httpClient = new HttpClient();
        }

        // 1. LISTELEME SAYFASI
        public async Task<IActionResult> Index()
        {
            List<HizmetViewModel> hizmetler = new List<HizmetViewModel>();

            var response = await _httpClient.GetAsync(_apiBaseUrl + "Hizmet");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                hizmetler = JsonConvert.DeserializeObject<List<HizmetViewModel>>(jsonString);
            }

            return View(hizmetler);
        }

        // 2. EKLEME SAYFASI (Formu Göster)
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // 3. EKLEME İŞLEMİ (Veriyi API'ye Gönder)
        [HttpPost]
        public async Task<IActionResult> Ekle(HizmetViewModel model)
        {
            // Resim seçildiyse API'ye yükle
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
                        model.KapakResimUrl = json["url"].ToString();
                    }
                }
            }

            model.AktifMi = true;
            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_apiBaseUrl + "Hizmet", stringContent);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");
            return View(model);
        }

        // 4. SİLME İŞLEMİ
        public async Task<IActionResult> Sil(int id)
        {
            var response = await _httpClient.DeleteAsync(_apiBaseUrl + "Hizmet/" + id);
            return RedirectToAction("Index");
        }
        // 5. GÜNCELLEME SAYFASI (Verileri Getir)
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Hizmet/" + id);

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var model = JsonConvert.DeserializeObject<HizmetViewModel>(jsonString);
                return View(model);
            }

            return RedirectToAction("Index");
        }

        // 6. GÜNCELLEME İŞLEMİ (Veriyi Kaydet)
        // 6. GÜNCELLEME İŞLEMİ (Resimli)
        [HttpPost]
        public async Task<IActionResult> Guncelle(HizmetViewModel model)
        {
            // Yeni resim seçildiyse yükle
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
                        model.KapakResimUrl = json["url"].ToString(); // Yeni URL'yi ata
                    }
                }
            }

            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_apiBaseUrl + "Hizmet/" + model.HizmetID, stringContent);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");
            return View(model);
        }
    }
}