namespace E_Commerce.Infrastructure
{
    public class CartItemRepo : GenericRepo<CartItem>, ICartItem
    {
        public CartItemRepo(AppDbContext db) : base(db)
        {

        }
    }
}
