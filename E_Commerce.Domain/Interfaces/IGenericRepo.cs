namespace E_Commerce.Domain
{
    public interface IGenericRepo<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, params Expression<Func<T, object>>[] Includes);
        Task AddAsync(T item);
        void Update(T item);
        void Delete(T item);
    }
}