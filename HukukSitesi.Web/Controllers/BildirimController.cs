using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HukukSitesi.Web.Controllers
{
    public class BildirimController : Controller
    {
        private readonly HttpClient _httpClient;

        public BildirimController()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IActionResult> Index()
        {
            var bildirimler = new List<BildirimViewModel>();
            var response = await _httpClient.GetAsync("https://localhost:7249/api/Dashboard/tumbildirimler");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                bildirimler = JsonConvert.DeserializeObject<List<BildirimViewModel>>(json);
            }

            return View(bildirimler);
        }
    }
}