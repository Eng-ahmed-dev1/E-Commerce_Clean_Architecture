namespace E_Commerce.Infrastructure
{
    public class CouponRepo : GenericRepo<Coupon>, ICouponRepo
    {
        public CouponRepo(AppDbContext db) : base(db)
        {

        }
    }
}
