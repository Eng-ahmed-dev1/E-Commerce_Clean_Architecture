namespace E_Commerce.Application
{
    public class CategoryUpdateViewModel
    {
        [Required]
        public int CategoryId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Url, MaxLength(255)]
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }

}
