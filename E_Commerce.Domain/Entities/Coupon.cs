namespace E_Commerce.Domain
{
    public class Coupon
    {
        [Key]
        public int CouponId { get; set; }

        [Required, MaxLength(50)]
        public string Code { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        [Required, MaxLength(20)]
        public DiscountType DiscountType { get; set; } // Percentage, Fixed

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MinimumPurchase { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? MaximumDiscount { get; set; }

        public int? UsageLimit { get; set; }

        public int UsageCount { get; set; } = 0;

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
    public enum DiscountType
    {
        Percentage,
        Fixed
    }
}
