using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IletisimController : ControllerBase
    {
        private readonly HukukContext _context;

        public IletisimController(HukukContext context)
        {
            _context = context;
        }

        // 1. TÜM MESAJLARI GETİR
        [HttpGet]
        public async Task<ActionResult<IEnumerable<IletisimMesaji>>> GetMesajlar()
        {
            return await _context.IletisimMesajlari.ToListAsync();
        }

        // 2. TEK BİR MESAJIN DETAYINI GETİR (Yeni Eklediğimiz)
        [HttpGet("{id}")]
        public async Task<ActionResult<IletisimMesaji>> GetMesaj(int id)
        {
            var mesaj = await _context.IletisimMesajlari.FindAsync(id);
            if (mesaj == null) return NotFound();
            return mesaj;
        }

        // 3. YENİ MESAJ EKLE (Gönder / Cevapla)
        [HttpPost]
        public async Task<ActionResult<IletisimMesaji>> PostMesaj(IletisimMesaji mesaj)
        {
            _context.IletisimMesajlari.Add(mesaj);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetMesaj), new { id = mesaj.IletisimMesajiID }, mesaj);
        }

        // 4. MESAJI OKUNDU OLARAK İŞARETLE
        [HttpPut("{id}/okundu")]
        public async Task<IActionResult> MesajiOkunduYap(int id)
        {
            var mesaj = await _context.IletisimMesajlari.FindAsync(id);
            if (mesaj == null) return NotFound();

            mesaj.OkunduMu = true;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // 5. MESAJI SİL
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMesaj(int id)
        {
            var mesaj = await _context.IletisimMesajlari.FindAsync(id);
            if (mesaj == null) return NotFound();

            _context.IletisimMesajlari.Remove(mesaj);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}