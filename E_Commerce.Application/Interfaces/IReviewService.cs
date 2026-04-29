namespace E_Commerce.Application
{
    public interface IReviewService
    {
        Task<Result<IEnumerable<ReviewReadViewModel>>> GetProductReviewsAsync(int productId);
        Task<Result<ReviewReadViewModel>> GetByIdAsync(int reviewId);
        Task<Result<int>> CreateAsync(int userId, ReviewCreateViewModel model);
        Task<Result<bool>> UpdateAsync(ReviewUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int reviewId);
        Task<Result<IEnumerable<ReviewReadViewModel>>> GetUserReviewsAsync(int userId);
    }
}