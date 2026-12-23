using System.ComponentModel.DataAnnotations;

namespace AntreanKlinikOnline.Models
{
    public class User
    {
        [Key]
        public int IdUser { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Admin";
    }
}