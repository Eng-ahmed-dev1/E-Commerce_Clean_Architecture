namespace E_Commerce.Application
{
    public class WishlistReadViewModel
    {
        public int WishlistId { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; }

        public string ProductImageUrl { get; set; }

        public decimal Price { get; set; }

        public decimal? DiscountPrice { get; set; }

        public bool IsInStock { get; set; }

        public DateTime AddedAt { get; set; }

        public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;

        public decimal FinalPrice => DiscountPrice ?? Price;
    }
}