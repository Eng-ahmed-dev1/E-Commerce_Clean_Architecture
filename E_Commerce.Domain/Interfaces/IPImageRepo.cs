namespace E_Commerce.Domain
{ 
    public interface IPImageRepo
    {
        Task AddImageAsync(ProductImage productImage);
        Task UpdateImageAsync(ProductImage productImage);
        Task DeleteImageAsync(ProductImage productImage);
    }
}
