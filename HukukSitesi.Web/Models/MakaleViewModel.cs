namespace HukukSitesi.Web.Models
{
    public class MakaleViewModel
    {
        public int MakaleID { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public string? Ozet { get; set; }
        public string? ResimUrl { get; set; }
        public DateTime YayinTarihi { get; set; }

        // Dosya yükleme için gerekli alan
        public IFormFile? ResimDosyasi { get; set; }
    }
}