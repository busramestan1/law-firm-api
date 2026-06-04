namespace HukukSitesi.API.Entities
{
    public class Makale
    {
        public int MakaleID { get; set; }
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public string? Ozet { get; set; }
        public string? ResimUrl { get; set; }
        public DateTime YayinTarihi { get; set; }
        public string? Slug { get; set; }
    }
}