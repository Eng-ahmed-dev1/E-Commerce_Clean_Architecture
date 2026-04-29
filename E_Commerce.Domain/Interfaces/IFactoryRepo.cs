namespace E_Commerce.Domain
{
    public interface IFactoryRepo
    {
        IGenericRepo<T> Create<T>() where T : class, new();
    }
}
