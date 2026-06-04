using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace HukukSitesi.Web.Controllers
{
    public class AyarlarController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public AyarlarController()
        {
            _httpClient = new HttpClient();
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "SiteAyarlari");
            var model = new SiteAyarlariViewModel();

            if (response.IsSuccessStatusCode)
            {
                var jsonString = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<SiteAyarlariViewModel>(jsonString);
            }
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Guncelle(SiteAyarlariViewModel model)
        {
            var jsonVeri = JsonConvert.SerializeObject(model);
            var content = new StringContent(jsonVeri, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiBaseUrl + "SiteAyarlari", content);

            if (response.IsSuccessStatusCode)
            {
                ViewBag.Mesaj = "Ayarlar başarıyla güncellendi.";
            }

            return View("Index", model);
        }
    }
}