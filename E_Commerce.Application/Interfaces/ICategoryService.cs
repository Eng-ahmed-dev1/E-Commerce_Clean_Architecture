namespace E_Commerce.Application
{
    public interface ICategoryService
    {
        Task<Result<IEnumerable<CategoryReadViewModel>>> GetAllAsync();
        Task<Result<CategoryReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateCategoryAsync(CategoryCreateViewModel model);
        Task<Result<bool>> UpdateCategoryAsync(CategoryUpdateViewModel model);
        Task<Result<bool>> DeleteCategoryAsync(int id);
    }
}