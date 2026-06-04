using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace HukukSitesi.Web.ViewComponents
{
    public class BildirimlerViewComponent : ViewComponent
    {
        private readonly HttpClient _httpClient;

        public BildirimlerViewComponent()
        {
            _httpClient = new HttpClient();
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var bildirimler = new List<BildirimViewModel>();
            var response = await _httpClient.GetAsync("https://localhost:7249/api/Dashboard/bildirimler");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                bildirimler = JsonConvert.DeserializeObject<List<BildirimViewModel>>(json);
            }

            return View(bildirimler); // Tasarıma gönder
        }
    }
}