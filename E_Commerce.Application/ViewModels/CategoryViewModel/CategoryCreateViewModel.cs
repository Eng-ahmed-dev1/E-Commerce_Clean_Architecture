namespace E_Commerce.Application
{
    public class CategoryCreateViewModel
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
        [MaxLength(255)]
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }

}
