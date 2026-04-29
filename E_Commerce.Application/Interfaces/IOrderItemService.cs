namespace E_Commerce.Application
{
    public interface IOrderItemService
    {
        // CRUD Operations
        Task<Result<IEnumerable<OrderItemReadViewModel>>> GetAllAsync();
        Task<Result<OrderItemReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(OrderItemCreateViewModel model);
        Task<Result<bool>> UpdateAsync(OrderItemUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        // Custom Methods
        Task<Result<IEnumerable<OrderItemReadViewModel>>> GetOrderItemsByOrderIdAsync(int orderId);
        Task<Result<decimal>> GetOrderItemTotalAsync(int orderItemId);
        Task<Result<decimal>> GetOrderTotalByOrderIdAsync(int orderId);
        Task<Result<int>> GetOrderItemCountByOrderIdAsync(int orderId);
    }
}