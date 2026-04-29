namespace E_Commerce.Application
{
    public class ProductImageUpdateViewModel
    {
        [Required]
        public int ProductImageId { get; set; }

        public bool IsPrimary { get; set; }

        [Range(0, int.MaxValue)]
        public int DisplayOrder { get; set; }
    }
}