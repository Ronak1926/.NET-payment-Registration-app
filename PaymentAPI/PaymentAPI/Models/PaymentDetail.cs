using System.ComponentModel.DataAnnotations;

namespace PaymentAPI.Models
{
    public class PaymentDetail
    {
        [Key]
        public int PaymentDetailId { get; set; }

        public int UserId { get; set; }

        [MaxLength(100)]
        public string CardOwnerName { get; set; } = "";

        [MaxLength(16)]
        public string CardNumber { get; set; } = "";

        //mm/yy
        [MaxLength(5)]
        public string ExpirationDate { get; set; } = "";

        [MaxLength(3)]
        public string SecurityCode { get; set; } = "";

        [Range(0, double.MaxValue)]
        public decimal Balance { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAtUtc { get; set; }
    }
}
