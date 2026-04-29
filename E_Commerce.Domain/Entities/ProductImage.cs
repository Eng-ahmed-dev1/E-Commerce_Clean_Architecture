namespace E_Commerce.Domain
{
    public class ProductImage
    {
        [Key]
        public int ProductImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required, MaxLength(255)]
        public string ImageUrl { get; set; }

        public bool IsPrimary { get; set; } = false;

        public int DisplayOrder { get; set; }

        // Navigation Properties
        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }
}
