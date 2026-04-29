namespace E_Commerce.Application
{
    public class CouponUpdateViewModel
    {
        [Required]
        public int CouponId { get; set; }

        [Required]
        [MaxLength(50)]
        [Display(Name = "Coupon Code")]
        public string Code { get; set; }

        [MaxLength(200)]
        public string Description { get; set; }

        [Required]
        public DiscountType DiscountType { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Discount value must be greater than 0")]
        public decimal DiscountValue { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Minimum purchase cannot be negative")]
        public decimal? MinimumPurchase { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Maximum discount cannot be negative")]
        public decimal? MaximumDiscount { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Usage limit must be at least 1")]
        public int? UsageLimit { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Usage count cannot be negative")]
        public int UsageCount { get; set; }

        [Required]
        [Display(Name = "Start Date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Display(Name = "End Date")]
        public DateTime EndDate { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; }
    }
}