using Microsoft.AspNetCore.Mvc;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DosyaController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;

        public DosyaController(IWebHostEnvironment env)
        {
            _env = env;
        }

        [HttpPost("yukle")]
        public async Task<IActionResult> ResimYukle(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Lütfen bir dosya seçin.");

            // 1. Klasör yolunu ayarla (wwwroot/uploads)
            string uploadPath = Path.Combine(_env.WebRootPath, "uploads");

            // Klasör yoksa oluştur
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            // 2. Dosya ismini benzersiz yap (çakışmayı önlemek için)
            // Örn: kalem.jpg -> 5f4dcc3b-1234-....jpg
            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            // 3. Dosyanın tam yolu
            string filePath = Path.Combine(uploadPath, uniqueFileName);

            // 4. Dosyayı kaydet
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // 5. Resmin erişim URL'sini oluştur
            // Örn: https://localhost:7000/uploads/5f4dcc3b....jpg
            string url = $"{Request.Scheme}://{Request.Host}/uploads/{uniqueFileName}";

            return Ok(new { url = url });
        }
    }
}