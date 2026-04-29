namespace E_Commerce.Application
{
    public class ReviewUpdateViewModel
    {
        [Required]
        public int ReviewId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "Rating must be between 1 and 5")]
        public int Rating { get; set; }

        [MaxLength(100)]
        public string Title { get; set; }

        [Required]
        [MaxLength(1000)]
        public string Comment { get; set; }
    }
}