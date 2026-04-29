namespace E_Commerce.Domain
{
    public interface IUnitOfWork : IDisposable, IAsyncDisposable
    {
        IGenericRepo<T> GetRepo<T>() where T : class, new();
        Task<int> CommitAsync();
    }
}
