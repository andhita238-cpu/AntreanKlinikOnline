using AntreanKlinikOnline.Models;
using KlinikAntrean_API.Models;
using Microsoft.EntityFrameworkCore;

namespace KlinikAntrean_API.Data
{
    public class KlinikDbContext : DbContext
    {
        public KlinikDbContext(DbContextOptions<KlinikDbContext> options) : base(options) { }

        public DbSet<Poli> Polis { get; set; } = null!;
        public DbSet<Dokter> Dokters { get; set; } = null!;
        public DbSet<Pasien> Pasiens { get; set; } = null!;
        public DbSet<Antrean> Antreans { get; set; } = null!;
        public DbSet<User> Users { get; set; }
    }
}