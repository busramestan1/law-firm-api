namespace HukukSitesi.Web.Models
{
    // Sadece bu ana taşıyıcı model kalacak. 
    public class KulHomeViewModel
    {
        public List<HizmetViewModel> Hizmetler { get; set; } = new List<HizmetViewModel>();
        public List<MakaleViewModel> Makaleler { get; set; } = new List<MakaleViewModel>();
    }
}