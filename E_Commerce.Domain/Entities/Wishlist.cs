namespace E_Commerce.Domain
{
    public class Wishlist
    {
        [Key]
        public int WishlistId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProductId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        // Navigation Properties
        [ForeignKey("UserId")]
        public virtual SystemUsers User { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product Product { get; set; }
    }

}
