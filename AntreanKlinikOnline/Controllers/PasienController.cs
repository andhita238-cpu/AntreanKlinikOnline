using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KlinikAntrean_API.Data;
using KlinikAntrean_API.Models;

namespace KlinikAntrean_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasienController : ControllerBase
    {
        private readonly KlinikDbContext _context;

        public PasienController(KlinikDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Pasien>>> GetAll()
        {
            return await _context.Pasiens.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Pasien>> Create(Pasien pasien)
        {
            _context.Pasiens.Add(pasien);
            await _context.SaveChangesAsync();
            return Ok(pasien);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            var pasien = await _context.Pasiens.FindAsync(id);
            if (pasien == null) return NotFound("Data Pasien tidak ditemukan.");

            _context.Pasiens.Remove(pasien);
            await _context.SaveChangesAsync();
            return Ok("Data Pasien berhasil dihapus.");
        }
    }
}