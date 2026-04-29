namespace E_Commerce.Application
{
    public interface IWishlistService
    {
        Task<Result<IEnumerable<WishlistReadViewModel>>> GetUserWishlistAsync(int userId);
        Task<Result<int>> AddToWishlistAsync(int userId, int productId);
        Task<Result<bool>> RemoveFromWishlistAsync(int wishlistId);
        Task<Result<bool>> IsInWishlistAsync(int userId, int productId);
        Task<Result<bool>> ClearWishlistAsync(int userId);
    }
}