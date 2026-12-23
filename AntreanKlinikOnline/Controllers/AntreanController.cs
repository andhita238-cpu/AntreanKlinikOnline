using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KlinikAntrean_API.Data;
using KlinikAntrean_API.Models;

namespace KlinikAntrean_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AntreanController : ControllerBase
    {
        private readonly KlinikDbContext _context;

        public AntreanController(KlinikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Antrean>>> GetAll()
        {
            var data = await _context.Antreans
                .Include(a => a.Pasien)
                .Include(a => a.Dokter)
                    .ThenInclude(d => d!.Poli)
                .ToListAsync();
            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult<Antrean>> Create(Antrean antrean)
        {
            _context.Antreans.Add(antrean);
            await _context.SaveChangesAsync();
            return Ok(antrean);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] string statusBaru)
        {
            var data = await _context.Antreans.FindAsync(id);
            if (data == null) return NotFound("Data antrean tidak ditemukan.");

            data.Status = statusBaru;
            await _context.SaveChangesAsync();
            return Ok(data);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.Antreans.FindAsync(id);
            if (data == null) return NotFound();

            _context.Antreans.Remove(data);
            await _context.SaveChangesAsync();
            return Ok("Antrean berhasil dihapus.");
        }
    }
}