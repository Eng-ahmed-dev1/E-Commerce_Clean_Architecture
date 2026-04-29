namespace E_Commerce.Domain
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }

        [Required, MaxLength(50)]
        public string OrderNumber { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SubTotal { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ShippingCost { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Tax { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Discount { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Required, MaxLength(50)]
        public OrderStatus OrderStatus { get; set; } // Pending, Processing, Shipped, Delivered, Cancelled

        [Required, MaxLength(50)]
        public string PaymentMethod { get; set; }

        [Required, MaxLength(50)]
        public PaymentStatusType PaymentStatus { get; set; } // Pending, Paid, Failed, Refunded

        // Shipping Address
        [Required, MaxLength(200)]
        public string ShippingStreet { get; set; }

        [Required, MaxLength(100)]
        public string ShippingCity { get; set; }

        [Required, MaxLength(100)]
        public string ShippingState { get; set; }

        [Required, MaxLength(100)]
        public string ShippingCountry { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        [MaxLength(500)]
        public string Notes { get; set; }

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual SystemUsers User { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public virtual Payment Payment { get; set; }
    }

}
