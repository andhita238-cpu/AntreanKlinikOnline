namespace AntreanKlinikClient.Models
{
    public class AntreanViewModel
    {
        public int IdAntrean { get; set; }
        public string NoAntrean { get; set; } = string.Empty;
        public DateTime TanggalPeriksa { get; set; } = DateTime.Now;
        public string Status { get; set; } = "Menunggu";
        public string NoRekamMedis { get; set; } = string.Empty;
        public string IdDokter { get; set; } = string.Empty;
    }
}