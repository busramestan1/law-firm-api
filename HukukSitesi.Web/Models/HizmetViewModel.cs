namespace HukukSitesi.Web.Models
{
    public class HizmetViewModel
    {
        public int HizmetID { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string? Ikon { get; set; }
        public bool AktifMi { get; set; }

        // YENİ EKLENENLER
        public string? KapakResimUrl { get; set; }
        public IFormFile? ResimDosyasi { get; set; } // Dosya yükleme için
    }
}