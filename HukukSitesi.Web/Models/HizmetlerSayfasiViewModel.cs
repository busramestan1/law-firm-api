namespace HukukSitesi.Web.Models
{
    public class HizmetlerSayfasiViewModel
    {
        // Projende zaten var olan HizmetViewModel'i kullanıyoruz
        public List<HizmetViewModel> Hizmetler { get; set; } = new List<HizmetViewModel>();

        // Sayfalama (Pagination) için
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}