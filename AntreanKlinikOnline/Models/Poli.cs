using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AntreanKlinikOnline.Models
{
    public class Poli
    {
        [Key]
        public string KodePoli { get; set; } = string.Empty;
        public string NamaPoli { get; set; } = string.Empty;
        public string LokasiRuangan { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Dokter> DaftarDokter { get; set; } = new List<Dokter>();
    }
}