namespace E_Commerce.Infrastructure
{
    public class CartRepo : GenericRepo<Cart>, ICartRepo
    {
        public CartRepo(AppDbContext db) : base(db)
        {

        }
    }
}
