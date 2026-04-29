namespace E_Commerce.Application
{
    public class OrderReadViewModel
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }

        public int UserId { get; set; }
        public string UserName { get; set; }
        public string UserEmail { get; set; }

        public decimal SubTotal { get; set; }        // Sum of all items before shipping/tax
        public decimal ShippingCost { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalAmount { get; set; }     // Final total after everything

        public OrderStatus Status { get; set; }
        public string StatusDisplay => Status.ToString(); // For UI display

        public string PaymentMethod { get; set; }
        public PaymentStatusType PaymentStatus { get; set; }
        public string PaymentStatusDisplay => PaymentStatus.ToString();

        public string ShippingStreet { get; set; }
        public string ShippingCity { get; set; }
        public string ShippingState { get; set; }
        public string ShippingCountry { get; set; }
        public string ShippingFullAddress =>
            $"{ShippingStreet}, {ShippingCity}, {ShippingState}, {ShippingCountry}";

        public DateTime OrderDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public DateTime? DeliveredDate { get; set; }

        public string? Notes { get; set; }

        public List<OrderItemReadViewModel> OrderItems { get; set; } = new List<OrderItemReadViewModel>();
        public int TotalItems { get; set; }
    }
}