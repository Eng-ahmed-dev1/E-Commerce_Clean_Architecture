namespace E_Commerce.Application
{
    public class OrderCreateViewModel
    {
        [Required]
        public int UserId { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Shipping cost cannot be negative")]
        public decimal ShippingCost { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Tax cannot be negative")]
        public decimal Tax { get; set; } = 0;

        [Range(0, double.MaxValue, ErrorMessage = "Discount cannot be negative")]
        public decimal Discount { get; set; } = 0;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public PaymentStatusType PaymentStatus { get; set; } = PaymentStatusType.Pending;

        [Required(ErrorMessage = "Payment method is required")]
        [MaxLength(50)]
        public string PaymentMethod { get; set; }

        // Shipping Address
        [Required(ErrorMessage = "Shipping street is required")]
        [MaxLength(200)]
        public string ShippingStreet { get; set; }

        [Required(ErrorMessage = "Shipping city is required")]
        [MaxLength(100)]
        public string ShippingCity { get; set; }

        [Required(ErrorMessage = "Shipping state is required")]
        [MaxLength(100)]
        public string ShippingState { get; set; }

        [Required(ErrorMessage = "Shipping country is required")]
        [MaxLength(100)]
        public string ShippingCountry { get; set; }

        [MaxLength(500)]
        public string? Notes { get; set; }

        // Order Items
        [Required(ErrorMessage = "Order items are required")]
        [MinLength(1, ErrorMessage = "The order should have at least one order item")]
        public List<OrderItemCreateViewModel> OrderItems { get; set; } = new List<OrderItemCreateViewModel>();
    }
}