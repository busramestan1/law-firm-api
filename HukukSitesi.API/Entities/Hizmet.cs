namespace HukukSitesi.API.Entities
{
    public class Hizmet
    {
        public int HizmetID { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public string? Ikon { get; set; }
        public string? KapakResimUrl { get; set; }
        public bool AktifMi { get; set; }
    }
}