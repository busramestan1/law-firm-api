namespace HukukSitesi.Web.Models
{
    public class BildirimViewModel
    {
        public string Baslik { get; set; }
        public string Ikon { get; set; }
        public string Renk { get; set; }
        public DateTime Tarih { get; set; }
        public string Link { get; set; }

        // Tarihi "Az önce", "3 saat önce" gibi formata çeviren akıllı özellik
        public string GecenSure
        {
            get
            {
                var sure = DateTime.Now - Tarih;
                if (sure.Days > 0) return $"{sure.Days} gün önce";
                if (sure.Hours > 0) return $"{sure.Hours} saat önce";
                if (sure.Minutes > 0) return $"{sure.Minutes} dk önce";
                return "Az önce";
            }
        }
    }
}