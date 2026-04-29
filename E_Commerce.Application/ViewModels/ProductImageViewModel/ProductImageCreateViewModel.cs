
namespace E_Commerce.Application
{
    public class ProductImageCreateViewModel
    {
        [Required(ErrorMessage = "Product ID is required")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Image file is required")]
        public IFormFile ImageFile { get; set; }

        public bool IsPrimary { get; set; } = false;

        [Range(0, int.MaxValue)]
        public int DisplayOrder { get; set; } = 0;
    }
}