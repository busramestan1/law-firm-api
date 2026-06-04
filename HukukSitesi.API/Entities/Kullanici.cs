using System;

namespace HukukSitesi.API.Entities
{
    public class Kullanici
    {
        public int KullaniciID { get; set; }

        public string AdSoyad { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        // Şifre açık metin olarak değil, geri döndürülemez Hash olarak tutulacak
        public string SifreHash { get; set; } = string.Empty;

        // Formdan gelecek ekstra bilgiler
        public string Telefon { get; set; } = string.Empty;
        public string Sehir { get; set; } = string.Empty;

        // 🚨 GÜVENLİK GÜNCELLEMESİ: Dışarıdan kayıt olan herkes varsayılan olarak "Muvekkil" olur!
        public string Rol { get; set; } = "Muvekkil";
        // ŞİFRE SIFIRLAMA İÇİN EKLENEN YENİ ALANLAR (Soru işareti (?) boş bırakılabilir anlamına gelir)
        public string? SifreSifirlamaKodu { get; set; }

        public DateTime? SifreSifirlamaSuresi { get; set; }

        // API Projesi -> Entities -> Kullanici.cs
        public string? ProfilResimYolu { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }
}