using System.ComponentModel.DataAnnotations;

namespace KlinikAntrean_API.Models
{
    public class Pasien
    {
        [Key]
        public string NoRekamMedis { get; set; } = string.Empty;
        public string NamaPasien { get; set; } = string.Empty;
        public string NoHp { get; set; } = string.Empty;
        public string Alamat { get; set; } = string.Empty;
    }
}