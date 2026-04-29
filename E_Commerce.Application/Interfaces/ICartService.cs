namespace E_Commerce.Application
{
    public interface ICartService
    {
        Task<Result<CartViewModel>> GetCartByUserIdAsync(int userId);
        Task<Result<bool>> AddToCartAsync(CartItemCreateViewModel model, int userId);
        Task<Result<bool>> UpdateQuantityAsync(CartItemUpdateViewModel model, int userId);
        Task<Result<bool>> RemoveItemAsync(int cartItemId, int userId);
        Task<Result<bool>> ClearCartAsync(int userId);
        Task<Result<CartViewModel>> ApplyCouponAsync(string couponCode, int userId);
        Task<Result<CartViewModel>> RemoveCouponAsync(int userId);

    }
}