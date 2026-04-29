
namespace E_Commerce.Application
{
    public interface ICartItemService
    {
        Task<Result<IEnumerable<CartItemReadViewModel>>> GetAllAsync();
        Task<Result<CartItemReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(CartItemCreateViewModel model);
        Task<Result<bool>> UpdateAsync(CartItemUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        // Custom Methods
        Task<Result<IEnumerable<CartItemReadViewModel>>> GetCartItemsByCartIdAsync(int cartId);
        Task<Result<decimal>> GetCartItemTotalAsync(int cartItemId);
    }
}