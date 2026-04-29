namespace E_Commerce.Infrastructure
{
    public class WishlistRepo : GenericRepo<Wishlist>, IWishlistRepo
    {
        public WishlistRepo(AppDbContext db) : base(db)
        {

        }
    }
}
