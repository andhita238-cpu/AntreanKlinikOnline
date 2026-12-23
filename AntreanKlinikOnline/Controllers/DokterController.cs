using AntreanKlinikOnline.Models;
using KlinikAntrean_API.Data;
using KlinikAntrean_API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KlinikAntrean_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DokterController : ControllerBase
    {
        private readonly KlinikDbContext _context;

        public DokterController(KlinikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Dokter>>> GetAll()
        {
            return await _context.Dokters.Include(d => d.Poli).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Dokter>> Create(Dokter dokter)
        {
            _context.Dokters.Add(dokter);
            await _context.SaveChangesAsync();
            return Ok(dokter);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var dokter = await _context.Dokters.FindAsync(id);
            if (dokter == null) return NotFound("Data Dokter tidak ditemukan.");

            _context.Dokters.Remove(dokter);
            await _context.SaveChangesAsync();
            return Ok("Data Dokter berhasil dihapus.");
        }
    }
}