namespace E_Commerce.Application
{
    public interface IOrderService
    {
        // CRUD Operations
        Task<Result<IEnumerable<OrderReadViewModel>>> GetAllAsync();
        Task<Result<OrderReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(OrderCreateViewModel model);
        Task<Result<bool>> UpdateAsync(OrderUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        // Order Management
        Task<Result<int>> CreateOrderFromCartAsync(int userId, string shippingAddress, string? couponCode = null);
        Task<Result<bool>> CancelOrderAsync(int orderId, int userId);
        Task<Result<bool>> UpdateOrderStatusAsync(int orderId, OrderStatus status);

        // Query Methods
        Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByUserIdAsync(int userId);
        Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByStatusAsync(OrderStatus status);
        Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<Result<OrderReadViewModel>> GetOrderWithDetailsAsync(int orderId);

        // Analytics
        Task<Result<decimal>> GetTotalOrderAmountByUserIdAsync(int userId);
        Task<Result<int>> GetOrderCountByStatusAsync(OrderStatus status);
        Task<Result<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null);
    }
}