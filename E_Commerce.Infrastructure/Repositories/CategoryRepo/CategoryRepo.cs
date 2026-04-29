namespace E_Commerce.Infrastructure
{
    public class CategoryRepo : GenericRepo<Category>, ICategoryRepo
    {
        public CategoryRepo(AppDbContext db) : base(db)
        {

        }
    }
}
