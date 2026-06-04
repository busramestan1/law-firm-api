namespace HukukSitesi.API.Entities
{
    public class ZiyaretciIstatistigi
    {
        public int Id { get; set; }
        public DateTime Tarih { get; set; } // Sadece gün bazında tutulacak
        public int ZiyaretSayisi { get; set; }
    }
}