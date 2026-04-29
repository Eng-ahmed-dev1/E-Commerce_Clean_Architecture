using System.ComponentModel.DataAnnotations.Schema;

namespace E_Commerce.Application
{
    public class PaymentCreateViewModel
    {
        [Required]
        public int OrderId { get; set; }

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }
        public PaymentStatusType Status { get; set; } = PaymentStatusType.Pending;

        public string TransactionId { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    }

}
