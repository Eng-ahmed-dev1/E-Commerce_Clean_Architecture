namespace E_Commerce.Infrastructure
{
    public class PaymentRepo : GenericRepo<Payment>
    {
        public PaymentRepo(AppDbContext db) : base(db)
        {

        }
    }
}
