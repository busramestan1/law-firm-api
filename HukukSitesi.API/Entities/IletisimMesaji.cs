namespace HukukSitesi.API.Entities
{
    public class IletisimMesaji
    {
        public int IletisimMesajiID { get; set; }
        public string AdSoyad { get; set; }
        public string Email { get; set; }
        public string Konu { get; set; }
        public string MesajMetni { get; set; }
        public bool OkunduMu { get; set; }
        public DateTime KayitTarihi { get; set; }

        // YENİ EKLENEN: Mesaj "Gelen" mi, "Giden" mi?
        public string? MesajYonu { get; set; }
    }
}