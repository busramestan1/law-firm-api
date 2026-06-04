namespace HukukSitesi.Web.Models
{
    public class MakalelerSayfasiViewModel
    {
        public List<MakaleViewModel> Makaleler { get; set; } = new List<MakaleViewModel>();
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}