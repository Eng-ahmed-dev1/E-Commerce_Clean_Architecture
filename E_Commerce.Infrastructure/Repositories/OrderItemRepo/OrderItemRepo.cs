namespace E_Commerce.Infrastructure
{
    public class OrderItemRepo : GenericRepo<OrderItem>, IOrderItemRepo
    {
        public OrderItemRepo(AppDbContext db) : base(db)
        {

        }
    }
}
