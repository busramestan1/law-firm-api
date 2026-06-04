namespace HukukSitesi.Web.Models
{
    public class DashboardViewModel
    {
        // Kutucuk Sayıları
        public int ToplamHizmet { get; set; }
        public int ToplamAvukat { get; set; } // İsmini netleştirdik
        public int OkunmamisMesaj { get; set; }
        public int ToplamMakale { get; set; }

        // Döviz Kurları (Canlı)
        public string Dolar { get; set; }
        public string Euro { get; set; }

        // YENİ EKLENENLER (Grafik İçin)
        public List<string> GrafikEtiketleri { get; set; } = new List<string>();
        public List<int> GrafikSayilari { get; set; } = new List<int>();

        // Listeler
        public List<MakaleViewModel> SonMakaleler { get; set; } = new List<MakaleViewModel>();
        public List<IslemHareketi> SonHareketler { get; set; } = new List<IslemHareketi>();
    }

    // Son hareketleri (Logları) tutacak basit bir sınıf
    public class IslemHareketi
    {
        public string Mesaj { get; set; } // "Ahmet Yılmaz avukat olarak eklendi"
        public string Tur { get; set; }   // "Makale", "Mesaj", "Avukat"
        public string Renk { get; set; }  // "success", "warning" vs.
        public DateTime Tarih { get; set; }
        public string ZamanGecen { get; set; } // "2 saat önce"
    }
}