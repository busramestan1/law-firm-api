using HukukSitesi.API.Data;
using HukukSitesi.API.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HukukSitesi.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HizmetController : ControllerBase
    {
        private readonly HukukContext _context;

        public HizmetController(HukukContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Hizmet>>> GetHizmetler()
        {
            return await _context.Hizmetler.Where(x => x.AktifMi).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Hizmet>> GetHizmet(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null) return NotFound();
            return hizmet;
        }

        [HttpPost]
        public async Task<ActionResult<Hizmet>> PostHizmet(Hizmet hizmet)
        {
            _context.Hizmetler.Add(hizmet);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetHizmet), new { id = hizmet.HizmetID }, hizmet);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutHizmet(int id, Hizmet hizmet)
        {
            if (id != hizmet.HizmetID) return BadRequest();
            _context.Entry(hizmet).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHizmet(int id)
        {
            var hizmet = await _context.Hizmetler.FindAsync(id);
            if (hizmet == null) return NotFound();
            _context.Hizmetler.Remove(hizmet);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}