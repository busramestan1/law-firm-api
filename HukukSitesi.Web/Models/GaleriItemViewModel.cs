namespace HukukSitesi.Web.Models
{
    public class GaleriItemViewModel
    {
        public int ItemID { get; set; } // İçeriğin ID'si (HizmetID, AvukatID vs.)
        public string ControllerAdi { get; set; } // Gideceği sayfa (Örn: "Avukat")
        public string Url { get; set; }
        public string Baslik { get; set; }
        public string Kategori { get; set; }
    }
}