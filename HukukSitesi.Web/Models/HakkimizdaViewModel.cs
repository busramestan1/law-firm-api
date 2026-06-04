namespace HukukSitesi.Web.Models
{
    // Sadece bu ana taşıyıcı model kalacak. 
    // AvukatViewModel projende zaten var olduğu için C# onu otomatik bulacak!
    public class HakkimizdaViewModel
    {
        public List<AvukatViewModel> Avukatlar { get; set; } = new List<AvukatViewModel>();

        // Sayfalama (Pagination) için gerekli değişkenler
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}