using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization; // 1. GÜVENLİK KÜTÜPHANESİ EKLENDİ

namespace HukukSitesi.Web.Controllers
{
    // 2. GÜVENLİK KALKANI: Artık buraya sadece yetkisi "Admin" olanlar girebilir!
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        // Burası senin API adresin olmalı (Swagger açıldığında adres çubuğunda yazar)
        private readonly string _apiBaseUrl = "https://localhost:7249/";
        private readonly HttpClient _httpClient;

        public AdminController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var model = new DashboardViewModel();

            // API'den özet bilgileri çekiyoruz
            var response = await _httpClient.GetAsync(_apiBaseUrl + "api/Dashboard/ozet");

            if (response.IsSuccessStatusCode)
            {
                // Gelen JSON verisini okuyup modelimize çeviriyoruz
                var jsonString = await response.Content.ReadAsStringAsync();
                model = JsonConvert.DeserializeObject<DashboardViewModel>(jsonString);
            }

            return View(model);
        }
    }
}