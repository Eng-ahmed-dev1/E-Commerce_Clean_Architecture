namespace E_Commerce.Infrastructure
{
    public class FactoryRepo : IFactoryRepo
    {
        private readonly AppDbContext _db;
        public FactoryRepo(AppDbContext db)
         => _db = db;
        public IGenericRepo<T> Create<T>() where T : class, new()
        {
            return new GenericRepo<T>(_db);
        }
    }
}
