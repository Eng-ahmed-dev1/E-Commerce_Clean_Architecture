
namespace E_Commerce.Application
{
    public interface IProductImageService
    {
        // CRUD Operations
        Task<Result<ProductImageReadViewModel>> GetByIdAsync(int id);
        Task<Result<IEnumerable<ProductImageReadViewModel>>> GetAllAsync();
        Task<Result<int>> CreateAsync(ProductImageCreateViewModel model);
        Task<Result<bool>> UpdateAsync(ProductImageUpdateViewModel model);
        Task<Result<bool>> DeleteByIdAsync(int id);

        // Custom Methods for Admin
        Task<Result<IEnumerable<ProductImageReadViewModel>>> GetImagesByProductIdAsync(int productId);
        Task<Result<bool>> SetAsPrimaryAsync(int imageId, int productId);
        Task<Result<bool>> DeleteByProductIdAsync(int productId);
        Task<Result<bool>> ReorderImagesAsync(int productId, List<int> imageIds);
        Task<Result<int>> GetImageCountByProductIdAsync(int productId);
        Task<Result<ProductImageReadViewModel>> GetPrimaryImageByProductIdAsync(int productId);
    }
}