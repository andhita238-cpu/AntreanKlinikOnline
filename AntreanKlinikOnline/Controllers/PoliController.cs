using AntreanKlinikOnline.Models;
using KlinikAntrean_API.Data;
using KlinikAntrean_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikAntrean_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PoliController : ControllerBase
    {
        private readonly KlinikDbContext _context;

        public PoliController(KlinikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Poli>>> GetAll()
        {
            return await _context.Polis.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Poli>> Create(Poli poli)
        {
            _context.Polis.Add(poli);
            await _context.SaveChangesAsync();
            return Ok(poli);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var poli = await _context.Polis.FindAsync(id);
            if (poli == null) return NotFound("Data Poli tidak ditemukan.");

            _context.Polis.Remove(poli);
            await _context.SaveChangesAsync();
            return Ok("Data Poli berhasil dihapus.");
        }
    }
}