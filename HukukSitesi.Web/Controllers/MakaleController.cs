using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace HukukSitesi.Web.Controllers
{
    public class MakaleController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public MakaleController()
        {
            _httpClient = new HttpClient();
        }

        // 1. LİSTELEME
        public async Task<IActionResult> Index()
        {
            List<MakaleViewModel> makaleler = new List<MakaleViewModel>();
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Makale");

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                makaleler = JsonConvert.DeserializeObject<List<MakaleViewModel>>(jsonString);
            }
            return View(makaleler);
        }

        // 2. EKLEME SAYFASI
        [HttpGet]
        public IActionResult Ekle()
        {
            return View();
        }

        // 3. EKLEME İŞLEMİ
        [HttpPost]
        public async Task<IActionResult> Ekle(MakaleViewModel model)
        {
            // Resim Yükleme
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

            model.YayinTarihi = DateTime.Now; // Tarihi otomatik ata

            // Kaydetme
            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_apiBaseUrl + "Makale", stringContent);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            return View(model);
        }

        // 4. GÜNCELLEME SAYFASI
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Makale/" + id);
            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                var model = JsonConvert.DeserializeObject<MakaleViewModel>(jsonString);
                return View(model);
            }
            return RedirectToAction("Index");
        }

        // 5. GÜNCELLEME İŞLEMİ
        [HttpPost]
        public async Task<IActionResult> Guncelle(MakaleViewModel model)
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
                        model.ResimUrl = json["url"].ToString();
                    }
                }
            }

            var jsonVeri = JsonConvert.SerializeObject(model);
            var stringContent = new StringContent(jsonVeri, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync(_apiBaseUrl + "Makale/" + model.MakaleID, stringContent);

            if (response.IsSuccessStatusCode) return RedirectToAction("Index");

            return View(model);
        }

        // 6. SİLME İŞLEMİ
        public async Task<IActionResult> Sil(int id)
        {
            await _httpClient.DeleteAsync(_apiBaseUrl + "Makale/" + id);
            return RedirectToAction("Index");
        }
    }
}