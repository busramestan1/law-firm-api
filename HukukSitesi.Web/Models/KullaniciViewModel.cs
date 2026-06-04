using Microsoft.AspNetCore.Http; // 1. Resim dosyası (IFormFile) için gerekli
using Newtonsoft.Json;           // 2. JsonIgnore'un Controller ile uyumlu çalışması için

namespace HukukSitesi.Web.Models
{
    public class KullaniciViewModel
    {
        public int KullaniciID { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string SifreHash { get; set; }
        public string Rol { get; set; }
        public string Telefon { get; set; }
        public string Sehir { get; set; }
        public DateTime OlusturmaTarihi { get; set; }

        // Veritabanından gelen resim yolu (Örn: /uploads/profiles/resim.jpg)
        public string? ProfilResimYolu { get; set; }

        // Formdan yüklenen dosya (Veritabanına gitmez, sadece API'ye taşınır)
        [JsonIgnore]
        public IFormFile? ProfilResimDosyasi { get; set; }
    }
}