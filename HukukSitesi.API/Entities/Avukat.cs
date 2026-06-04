namespace HukukSitesi.API.Entities
{
    public class Avukat
    {
        public int AvukatID { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Unvan { get; set; }
        public string? Biyografi { get; set; }
        public string? ResimUrl { get; set; }
        public int SiraNo { get; set; }
    }
}