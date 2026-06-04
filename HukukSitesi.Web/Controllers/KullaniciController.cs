using HukukSitesi.API.Entities;
using HukukSitesi.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Net.Http.Headers;

namespace HukukSitesi.Web.Controllers
{
    public class KullaniciController : Controller
    {
        private readonly string _apiBaseUrl = "https://localhost:7249/api/";
        private readonly HttpClient _httpClient;

        public KullaniciController()
        {
            _httpClient = new HttpClient();
        }

        // 1. LİSTELEME
        public async Task<IActionResult> Index()
        {
            List<KullaniciViewModel> kullanicilar = new List<KullaniciViewModel>();
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Kullanici");
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                kullanicilar = JsonConvert.DeserializeObject<List<KullaniciViewModel>>(json);
            }
            return View(kullanicilar);
        }

        [HttpGet]
        public IActionResult Ekle() => View();

        // 2. KULLANICI EKLEME (Dosya Yükleme Destekli)
        [HttpPost]
        public async Task<IActionResult> Ekle(KullaniciViewModel model)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                // 1. Dosya varsa içeriğe ekle
                if (model.ProfilResimDosyasi != null)
                {
                    var fileContent = new StreamContent(model.ProfilResimDosyasi.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.ProfilResimDosyasi.ContentType);
                    content.Add(fileContent, "ProfilResimDosyasi", model.ProfilResimDosyasi.FileName);
                }

                // 2. Diğer verileri hazırla
                model.SifreHash = SifreleSHA256(model.SifreHash);
                model.OlusturmaTarihi = DateTime.Now;

                // Model verilerini tek tek ekliyoruz (Multipart form data formatı için)
                content.Add(new StringContent(model.AdSoyad ?? ""), "AdSoyad");
                content.Add(new StringContent(model.Email ?? ""), "Email");
                content.Add(new StringContent(model.SifreHash ?? ""), "SifreHash");
                content.Add(new StringContent(model.Rol ?? "User"), "Rol");
                content.Add(new StringContent(model.Sehir ?? ""), "Sehir");
                content.Add(new StringContent(model.Telefon ?? ""), "Telefon");

                var response = await _httpClient.PostAsync(_apiBaseUrl + "Kullanici", content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Basari"] = "Kullanıcı başarıyla eklendi.";
                    return RedirectToAction("Index");
                }

                TempData["Hata"] = "Kayıt Başarısız! API Hatası: " + response.StatusCode;
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Hata"] = "Sistemsel Hata: " + ex.Message;
                return View(model);
            }
        }

        // 3. GÜNCELLEME SAYFASINI AÇ
        [HttpGet]
        public async Task<IActionResult> Guncelle(int id)
        {
            var response = await _httpClient.GetAsync(_apiBaseUrl + "Kullanici/" + id);
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var model = JsonConvert.DeserializeObject<KullaniciViewModel>(json);
                return View(model);
            }
            return RedirectToAction("Index");
        }

        // 4. GÜNCELLEME İŞLEMİ (Dosya Yükleme Destekli)
        [HttpPost]
        public async Task<IActionResult> Guncelle(KullaniciViewModel model)
        {
            try
            {
                using var content = new MultipartFormDataContent();

                // Dosya seçildiyse ekle
                if (model.ProfilResimDosyasi != null)
                {
                    var fileContent = new StreamContent(model.ProfilResimDosyasi.OpenReadStream());
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue(model.ProfilResimDosyasi.ContentType);
                    content.Add(fileContent, "ProfilResimDosyasi", model.ProfilResimDosyasi.FileName);
                }

                // Mevcut verileri çekip şifre ve tarih koruması yap
                var oldUserRes = await _httpClient.GetAsync(_apiBaseUrl + "Kullanici/" + model.KullaniciID);
                if (oldUserRes.IsSuccessStatusCode)
                {
                    var oldUser = JsonConvert.DeserializeObject<KullaniciViewModel>(await oldUserRes.Content.ReadAsStringAsync());

                    // Şifre boşsa eskisini koru, doluysa hashle
                    if (string.IsNullOrEmpty(model.SifreHash))
                    {
                        model.SifreHash = oldUser.SifreHash;
                    }
                    else
                    {
                        model.SifreHash = SifreleSHA256(model.SifreHash);
                    }

                    model.OlusturmaTarihi = oldUser.OlusturmaTarihi;

                    // Eğer yeni resim seçilmediyse eskisini koru (API tarafı bunu yönetmeli)
                    content.Add(new StringContent(oldUser.ProfilResimYolu ?? ""), "ProfilResimYolu");
                }

                content.Add(new StringContent(model.KullaniciID.ToString()), "KullaniciID");
                content.Add(new StringContent(model.AdSoyad ?? ""), "AdSoyad");
                content.Add(new StringContent(model.Email ?? ""), "Email");
                content.Add(new StringContent(model.SifreHash ?? ""), "SifreHash");
                content.Add(new StringContent(model.Rol ?? ""), "Rol");
                content.Add(new StringContent(model.Sehir ?? ""), "Sehir");
                content.Add(new StringContent(model.Telefon ?? ""), "Telefon");

                var response = await _httpClient.PutAsync(_apiBaseUrl + "Kullanici/" + model.KullaniciID, content);

                if (response.IsSuccessStatusCode)
                {
                    TempData["Basari"] = "Kullanıcı başarıyla güncellendi.";
                    return RedirectToAction("Index");
                }

                TempData["Hata"] = "Güncelleme Başarısız! API Hatası: " + response.StatusCode;
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Hata"] = "Sistemsel Hata: " + ex.Message;
                return View(model);
            }
        }

        // 5. SİLME
        public async Task<IActionResult> Sil(int id)
        {
            var response = await _httpClient.DeleteAsync(_apiBaseUrl + "Kullanici/" + id);

            if (response.IsSuccessStatusCode)
            {
                TempData["Basari"] = "Kullanıcı başarıyla silindi.";
            }
            else
            {
                TempData["Hata"] = "Silme işlemi başarısız oldu.";
            }

            return RedirectToAction("Index");
        }

        private string SifreleSHA256(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return "";
            using var sha256Hash = System.Security.Cryptography.SHA256.Create();
            byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(metin));
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < bytes.Length; i++) builder.Append(bytes[i].ToString("x2"));
            return builder.ToString();
        }
    }
}