namespace E_Commerce.Infrastructure
{
    public class OrderRepo : GenericRepo<Order>, IOrderRepo
    {
        public OrderRepo(AppDbContext db) : base(db)
        {
        }
    }

}