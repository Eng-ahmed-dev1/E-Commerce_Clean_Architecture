namespace E_Commerce.Application
{
    public class WishlistUpdateViewModel
    {
        [Required]
        public int WishlistId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ProductId { get; set; }
    }
}