namespace E_Commerce.Application
{
    public class ReviewReadViewModel
    {
        public int ReviewId { get; set; }

        public int ProductId { get; set; }

        public string UserName { get; set; }

        public int Rating { get; set; }

        public string Title { get; set; }

        public string Comment { get; set; }

        public bool IsVerifiedPurchase { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}