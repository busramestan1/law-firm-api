using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvukatController : ControllerBase
    {
        private readonly HukukContext _context;

        public AvukatController(HukukContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Avukat>>> GetAvukatlar()
        {
            // Sıra numarasına göre sıralı gelsin
            return await _context.Avukatlar.OrderBy(x => x.SiraNo).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Avukat>> GetAvukat(int id)
        {
            var avukat = await _context.Avukatlar.FindAsync(id);
            if (avukat == null) return NotFound();
            return avukat;
        }

        [HttpPost]
        public async Task<ActionResult<Avukat>> PostAvukat(Avukat avukat)
        {
            _context.Avukatlar.Add(avukat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAvukat), new { id = avukat.AvukatID }, avukat);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAvukat(int id, Avukat avukat)
        {
            if (id != avukat.AvukatID) return BadRequest();
            _context.Entry(avukat).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvukat(int id)
        {
            var avukat = await _context.Avukatlar.FindAsync(id);
            if (avukat == null) return NotFound();
            _context.Avukatlar.Remove(avukat);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}