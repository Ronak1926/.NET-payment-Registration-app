using System.ComponentModel.DataAnnotations;

namespace PaymentAPI.Models
{
    public class AppUser
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Name { get; set; } = "";

        [MaxLength(256)]
        public string Email { get; set; } = "";

        public string PasswordHash { get; set; } = "";

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
