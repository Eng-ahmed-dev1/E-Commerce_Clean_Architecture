namespace E_Commerce.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _db;
        private readonly Dictionary<Type, object> _repositories = new();
        private readonly FactoryRepo _factory;
        public UnitOfWork(AppDbContext db)
        {
            _db = db;
            _factory = new FactoryRepo(db);
        }

        public async Task<int> CommitAsync()
        {
            return await _db.SaveChangesAsync();
        }
        public IGenericRepo<T> GetRepo<T>() where T : class, new()
        {
            var type = typeof(T);
            if (!_repositories.ContainsKey(type))
            {
                var newInstance = _factory.Create<T>();
                _repositories[type] = newInstance;
            }
            return (IGenericRepo<T>)_repositories[type];
        }
        public void Dispose()
        {
            _db.Dispose();
        }
        public async ValueTask DisposeAsync()
        {
            await _db.DisposeAsync();
        }
    }
}