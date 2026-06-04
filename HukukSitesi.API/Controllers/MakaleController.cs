using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MakaleController : ControllerBase
    {
        private readonly HukukContext _context;

        // Veritabanı bağlantısını buraya çağırıyoruz (Dependency Injection)
        public MakaleController(HukukContext context)
        {
            _context = context;
        }

        // 1. TÜM MAKALELERİ GETİR (Listeleme)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Makale>>> GetMakaleler()
        {
            return await _context.Makaleler.ToListAsync();
        }

        // 2. TEK BİR MAKALE GETİR (Detay Sayfası İçin)
        [HttpGet("{id}")]
        public async Task<ActionResult<Makale>> GetMakale(int id)
        {
            var makale = await _context.Makaleler.FindAsync(id);

            if (makale == null)
            {
                return NotFound("Böyle bir makale bulunamadı.");
            }

            return makale;
        }

        // 3. YENİ MAKALE EKLE
        [HttpPost]
        public async Task<ActionResult<Makale>> PostMakale(Makale makale)
        {
            // Tarih girilmediyse şu anı ata
            if (makale.YayinTarihi == DateTime.MinValue)
                makale.YayinTarihi = DateTime.Now;

            _context.Makaleler.Add(makale);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMakale), new { id = makale.MakaleID }, makale);
        }

        // 4. MAKALE GÜNCELLE
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMakale(int id, Makale makale)
        {
            if (id != makale.MakaleID)
            {
                return BadRequest("ID uyuşmazlığı var.");
            }

            _context.Entry(makale).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Makaleler.Any(e => e.MakaleID == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // Başarılı ama içerik dönmeye gerek yok
        }

        // 5. MAKALE SİL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMakale(int id)
        {
            var makale = await _context.Makaleler.FindAsync(id);
            if (makale == null)
            {
                return NotFound();
            }

            _context.Makaleler.Remove(makale);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}