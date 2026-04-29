namespace E_Commerce.Application
{
    public class CartItemReadViewModel
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public decimal Total { get; set; }
        public int AvailableStock { get; set; }
        public string CategoryName { get; set; }
    }
}
