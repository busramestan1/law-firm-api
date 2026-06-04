using Microsoft.AspNetCore.Http; // IFormFile için bu kütüphane şart!

namespace HukukSitesi.Web.Models
{
    public class ProfilViewModel
    {
        // Temel Bilgiler
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string? Telefon { get; set; }
        public string? Sehir { get; set; }

        // --- YENİ EKLENENLER (Hata Çözümü İçin) ---

        // Veritabanından gelen resim yolunu tutar (Örn: /uploads/profiles/resim.jpg)
        public string? ProfilResimYolu { get; set; }

        // Formdan yüklenen dosyayı tutar (Controller'da işlenir)
        public IFormFile? ProfilResimDosyasi { get; set; }

        // Şifre Değiştirme Alanları
        public string? EskiSifre { get; set; }
        public string? YeniSifre { get; set; }
        public string? YeniSifreTekrar { get; set; }
    }
}