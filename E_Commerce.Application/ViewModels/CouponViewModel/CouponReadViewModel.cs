namespace E_Commerce.Application
{
    public class CouponReadViewModel
    {
        public int CouponId { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public DiscountType DiscountType { get; set; }

        public decimal DiscountValue { get; set; }

        public decimal? MinimumPurchase { get; set; }

        public decimal? MaximumDiscount { get; set; }

        public int? UsageLimit { get; set; }

        public int UsageCount { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool IsActive { get; set; }

    }
}