namespace E_Commerce.Infrastructure
{
    public class ProductRepo : GenericRepo<Product>, IProductRepo
    {
        public ProductRepo(AppDbContext db) : base(db)
        {

        }

    }
}
