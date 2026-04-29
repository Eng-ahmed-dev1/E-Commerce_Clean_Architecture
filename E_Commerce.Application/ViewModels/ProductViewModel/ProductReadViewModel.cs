namespace E_Commerce.Application
{
    public class ProductReadViewModel
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string SKU { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public double? Rating { get; set; }
        public int ReviewCount { get; set; }
        public string PrimaryImageUrl { get; set; }
        public List<string> ImageUrls { get; set; }
        public bool IsActive { get; set; }
        public bool IsFeatured { get; set; }

        public bool IsInStock => StockQuantity > 0;

        public bool HasDiscount => DiscountPrice.HasValue && DiscountPrice < Price;

        public decimal FinalPrice => DiscountPrice ?? Price;

        public decimal? DiscountPercentage => HasDiscount
            ? Math.Round(((Price - DiscountPrice.Value) / Price) * 100, 0)
            : null;
    }
}   