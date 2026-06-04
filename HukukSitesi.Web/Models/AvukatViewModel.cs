namespace HukukSitesi.Web.Models
{
    public class AvukatViewModel
    {
        public int AvukatID { get; set; }
        public string AdSoyad { get; set; }
        public string? Unvan { get; set; }
        public string? Biyografi { get; set; }
        public string? ResimUrl { get; set; } // Veritabanındaki resim yolu
        public int SiraNo { get; set; }

        // Sadece dosya yüklerken kullanacağımız geçici alan
        public IFormFile? ResimDosyasi { get; set; }
    }
}