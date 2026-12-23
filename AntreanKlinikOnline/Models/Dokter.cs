using KlinikAntrean_API.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AntreanKlinikOnline.Models
{
    public class Dokter
    {
        [Key]
        public string IdDokter { get; set; } = string.Empty;
        public string NamaDokter { get; set; } = string.Empty;
        public string Spesialisasi { get; set; } = string.Empty;

        public string? KodePoli { get; set; }
        [ForeignKey("KodePoli")]
        public Poli? Poli { get; set; }
    }
}