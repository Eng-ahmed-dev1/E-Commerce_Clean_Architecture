namespace E_Commerce.Application
{
    public class ProductImageReadViewModel
    {
        public int ProductImageId { get; set; }

        public int ProductId { get; set; }

        public string ImageUrl { get; set; }

        public bool IsPrimary { get; set; }

        public int DisplayOrder { get; set; }
    }
}