using AntreanKlinikOnline.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KlinikAntrean_API.Models
{
    public class Antrean
    {
        [Key]
        public int IdAntrean { get; set; }
        public string NoAntrean { get; set; } = string.Empty;
        public DateTime TanggalPeriksa { get; set; }
        public string Status { get; set; } = "Menunggu";

        public string NoRekamMedis { get; set; } = string.Empty;
        [ForeignKey("NoRekamMedis")]
        public Pasien? Pasien { get; set; }

        public string IdDokter { get; set; } = string.Empty;
        [ForeignKey("IdDokter")]
        public Dokter? Dokter { get; set; }
    }
}