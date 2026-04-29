namespace E_Commerce.Domain
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required, MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        [MaxLength(255)]
        public string? ImageUrl { get; set; } 

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
