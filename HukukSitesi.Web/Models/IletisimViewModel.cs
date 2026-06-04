namespace HukukSitesi.Web.Models
{
    public class IletisimViewModel
    {
        public int IletisimMesajiID { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Konu { get; set; }
        public string MesajMetni { get; set; }
        // ... (diğerleri duruyor)
        public bool OkunduMu { get; set; }
        public DateTime KayitTarihi { get; set; }

        // YENİ ALAN
        public string? MesajYonu { get; set; }
    }
}