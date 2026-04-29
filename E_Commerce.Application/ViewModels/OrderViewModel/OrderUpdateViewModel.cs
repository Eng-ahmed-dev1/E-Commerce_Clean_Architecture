namespace E_Commerce.Application
{
    public class OrderUpdateViewModel
    {
        [Required]
        public int OrderId { get; set; }

        [Required]
        public OrderStatus Status { get; set; }

        [Required]
        public PaymentStatusType PaymentStatus { get; set; }

        [Range(0, double.MaxValue)]
        public decimal ShippingCost { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Tax { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Discount { get; set; }

        [Required, MaxLength(200)]
        public string ShippingStreet { get; set; }

        [Required, MaxLength(100)]
        public string ShippingCity { get; set; }

        [Required, MaxLength(100)]
        public string ShippingState { get; set; }

        [Required, MaxLength(100)]
        public string ShippingCountry { get; set; }

        public DateTime? ShippedDate { get; set; }

        public DateTime? DeliveredDate { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; }
    }
}