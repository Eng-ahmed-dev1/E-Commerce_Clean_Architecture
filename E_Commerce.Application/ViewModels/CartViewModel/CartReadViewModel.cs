namespace E_Commerce.Application
{
    public class CartViewModel
    {
        public int CartId { get; set; }
        public List<CartItemReadViewModel> CartItems { get; set; }
        public decimal Subtotal { get; set; }
        public string CouponCode { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public bool IsCouponApplied { get; set; }
        public string CouponMessage { get; set; } // Success or Error
    }
}
