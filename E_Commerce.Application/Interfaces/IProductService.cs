namespace E_Commerce.Application
{
    public interface IProductService
    {
        // CRUD Operations
        Task<Result<IEnumerable<ProductReadViewModel>>> GetAllAsync();
        Task<Result<ProductReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(ProductCreateViewModel model);
        Task<Result<bool>> UpdateAsync(ProductUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        // Product Management
        Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsByCategoryIdAsync(int categoryId);
        Task<Result<IEnumerable<ProductReadViewModel>>> SearchProductsAsync(string searchTerm);
        Task<Result<IEnumerable<ProductReadViewModel>>> AdvancedSearchAsync(
            string searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string categoryName = null,
            bool? isFeatured = null);
        Task<Result<IEnumerable<ProductReadViewModel>>> GetFeaturedProductsAsync();
        Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsOnSaleAsync();

        // Stock Management
        Task<Result<bool>> UpdateStockAsync(int productId, int quantity);
        Task<Result<bool>> ReduceStockAsync(int productId, int quantity);
        Task<Result<bool>> IncreaseStockAsync(int productId, int quantity);
        Task<Result<bool>> CheckStockAvailabilityAsync(int productId, int requestedQuantity);

        // Product Filtering & Sorting
        Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice);
        Task<Result<IEnumerable<ProductReadViewModel>>> GetTopSellingProductsAsync(int count = 10);
        Task<Result<IEnumerable<ProductReadViewModel>>> GetNewArrivalsAsync(int days = 30);

        // Analytics
        Task<Result<int>> GetProductCountByCategoryAsync(int categoryId);
        Task<Result<int>> GetOutOfStockProductsCountAsync();
        Task<Result<int>> GetLowStockProductsCountAsync(int threshold = 10);
    }
}