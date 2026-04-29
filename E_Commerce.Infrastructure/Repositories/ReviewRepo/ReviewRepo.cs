namespace E_Commerce.Infrastructure
{
    public class ReviewRepo : GenericRepo<Review>, IReviewRepo
    {
        public ReviewRepo(AppDbContext db) : base(db)
        {

        }
    }
}
