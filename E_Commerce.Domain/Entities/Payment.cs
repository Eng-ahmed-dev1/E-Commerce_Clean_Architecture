namespace E_Commerce.Domain
{
    public class Payment
    {
        [Key]
        public int PaymentId { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required]
        public PaymentStatusType PaymentStatus { get; set; } = PaymentStatusType.Pending;

        [MaxLength(100)]
        public string? PaymentMethod { get; set; }

        [MaxLength(255)]
        public string? TransactionReference { get; set; }

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        // Refund related
        [Column(TypeName = "decimal(18,2)")]
        public decimal? RefundAmount { get; set; }

        public DateTime? RefundDate { get; set; }

        // Failure related
        [MaxLength(500)]
        public string? FailureReason { get; set; }

        // Navigation Properties
        [ForeignKey("OrderId")]
        public virtual Order Order { get; set; }
    }
    public enum PaymentStatusType
    {
        Pending,
        Paid,
        Failed,
        Refunded,
        Completed,
        Cancelled

    }
}