
namespace E_Commerce.Application
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string AllOrdersCacheKey = "all_orders";
        private const string OrderCacheKeyPrefix = "order_";
        private const string UserOrdersCachePrefix = "user_orders_";
        private const string OrdersByStatusCachePrefix = "orders_by_status_";
        private const string OrderDetailsPrefix = "order_details_";

        public OrderService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<OrderReadViewModel>>> GetAllAsync()
        {
            var cachedOrders = await _cacheService.GetAsync<IEnumerable<Order>>(AllOrdersCacheKey);

            if (cachedOrders != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<OrderReadViewModel>>(cachedOrders);
                return Result<IEnumerable<OrderReadViewModel>>.Success(cachedResult);
            }

            var orders = await _unitOfWork.GetRepo<Order>().GetAllAsync();

            await _cacheService.SetAsync(AllOrdersCacheKey, orders, TimeSpan.FromMinutes(10));

            var result = _mapper.Map<IEnumerable<OrderReadViewModel>>(orders);
            return Result<IEnumerable<OrderReadViewModel>>.Success(result);
        }

        public async Task<Result<OrderReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{OrderCacheKeyPrefix}{id}";
            var cachedOrder = await _cacheService.GetAsync<Order>(cacheKey);

            if (cachedOrder is not null)
            {
                var cacheResult = _mapper.Map<OrderReadViewModel>(cachedOrder);
                return Result<OrderReadViewModel>.Success(cacheResult);
            }

            var order = await _unitOfWork.GetRepo<Order>().GetByIdAsync(id);

            if (order is null)
                return Result<OrderReadViewModel>.Failure("ORDER_NOT_FOUND", "Order not found");

            await _cacheService.SetAsync(cacheKey, order, TimeSpan.FromHours(1));

            var result = _mapper.Map<OrderReadViewModel>(order);
            return Result<OrderReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(OrderCreateViewModel model)
        {
            var order = _mapper.Map<Order>(model);
            order.OrderDate = DateTime.UtcNow;
            order.OrderStatus = OrderStatus.Pending;

            await _unitOfWork.GetRepo<Order>().AddAsync(order);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrdersCacheKey);
            await _cacheService.RemoveAsync($"{UserOrdersCachePrefix}{order.UserId}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{OrderStatus.Pending}");

            return Result<int>.Success(order.OrderId);
        }

        public async Task<Result<bool>> UpdateAsync(OrderUpdateViewModel model)
        {
            var order = await _unitOfWork.GetRepo<Order>().GetByIdAsync(model.OrderId);

            if (order is null)
                return Result<bool>.Failure("ORDER_NOT_FOUND", "Order not found");

            var oldStatus = order.OrderStatus;
            _mapper.Map(model, order);

            _unitOfWork.GetRepo<Order>().Update(order);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrdersCacheKey);
            await _cacheService.RemoveAsync($"{OrderCacheKeyPrefix}{model.OrderId}");
            await _cacheService.RemoveAsync($"{UserOrdersCachePrefix}{order.UserId}");
            await _cacheService.RemoveAsync($"{OrderDetailsPrefix}{model.OrderId}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{oldStatus}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{order.OrderStatus}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var order = await _unitOfWork.GetRepo<Order>().GetByIdAsync(id);

            if (order is null)
                return Result<bool>.Failure("ORDER_NOT_FOUND", "Order not found");

            _unitOfWork.GetRepo<Order>().Delete(order);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrdersCacheKey);
            await _cacheService.RemoveAsync($"{OrderCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{UserOrdersCachePrefix}{order.UserId}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{order.OrderStatus}");

            return Result<bool>.Success(true);
        }

        // Query Methods with Cache
        public async Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByUserIdAsync(int userId)
        {
            string cacheKey = $"{UserOrdersCachePrefix}{userId}";
            var cachedOrders = await _cacheService.GetAsync<IEnumerable<Order>>(cacheKey);

            if (cachedOrders != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<OrderReadViewModel>>(cachedOrders);
                return Result<IEnumerable<OrderReadViewModel>>.Success(cachedResult);
            }

            var allOrders = await _unitOfWork.GetRepo<Order>().FindAsync(x => x.UserId == userId);

            if (!allOrders.Any())
                return Result<IEnumerable<OrderReadViewModel>>.Failure("ORDERS_NOT_FOUND", "No orders found");

            await _cacheService.SetAsync(cacheKey, allOrders, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<IEnumerable<OrderReadViewModel>>(allOrders);
            return Result<IEnumerable<OrderReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByStatusAsync(OrderStatus status)
        {
            string cacheKey = $"{OrdersByStatusCachePrefix}{status}";
            var cachedOrders = await _cacheService.GetAsync<IEnumerable<Order>>(cacheKey);

            if (cachedOrders != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<OrderReadViewModel>>(cachedOrders);
                return Result<IEnumerable<OrderReadViewModel>>.Success(cachedResult);
            }

            var allOrders = await _unitOfWork.GetRepo<Order>().FindAsync(x => x.OrderStatus == status);

            if (!allOrders.Any())
                return Result<IEnumerable<OrderReadViewModel>>.Failure("ORDERS_NOT_FOUND", "No orders found");

            await _cacheService.SetAsync(cacheKey, allOrders, TimeSpan.FromMinutes(10));

            var result = _mapper.Map<IEnumerable<OrderReadViewModel>>(allOrders);
            return Result<IEnumerable<OrderReadViewModel>>.Success(result);
        }

        public async Task<Result<bool>> CancelOrderAsync(int orderId, int userId)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>().FindAsync(x => x.OrderId == orderId && x.UserId == userId);
            var order = allOrders.FirstOrDefault();

            if (order is null)
                return Result<bool>.Failure("ORDER_NOT_FOUND", "Order not found");

            var oldStatus = order.OrderStatus;
            order.OrderStatus = OrderStatus.Cancelled;

            _unitOfWork.GetRepo<Order>().Update(order);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrdersCacheKey);
            await _cacheService.RemoveAsync($"{OrderCacheKeyPrefix}{orderId}");
            await _cacheService.RemoveAsync($"{UserOrdersCachePrefix}{userId}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{oldStatus}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{OrderStatus.Cancelled}");

            return Result<bool>.Success(true);
        }

        // Not implemented method
        public Task<Result<int>> CreateOrderFromCartAsync(int userId, string shippingAddress, string? couponCode = null)
        {
            throw new NotImplementedException();
        }

        public async Task<Result<bool>> UpdateOrderStatusAsync(int orderId, OrderStatus status)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>().FindAsync(x => x.OrderId == orderId);
            var order = allOrders.FirstOrDefault();

            if (order is null)
                return Result<bool>.Failure("ORDER_NOT_FOUND", "Order not found");

            var oldStatus = order.OrderStatus;
            order.OrderStatus = status;

            _unitOfWork.GetRepo<Order>().Update(order);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{OrderCacheKeyPrefix}{orderId}");
            await _cacheService.RemoveAsync($"{UserOrdersCachePrefix}{order.UserId}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{oldStatus}");
            await _cacheService.RemoveAsync($"{OrdersByStatusCachePrefix}{status}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<IEnumerable<OrderReadViewModel>>> GetOrdersByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>()
                .FindAsync(x => x.OrderDate >= startDate && x.OrderDate <= endDate);

            if (!allOrders.Any())
                return Result<IEnumerable<OrderReadViewModel>>.Failure("ORDERS_NOT_FOUND", "No orders found in this date range");

            var result = _mapper.Map<IEnumerable<OrderReadViewModel>>(allOrders);
            return Result<IEnumerable<OrderReadViewModel>>.Success(result);
        }

        public async Task<Result<OrderReadViewModel>> GetOrderWithDetailsAsync(int orderId)
        {
            string cacheKey = $"{OrderDetailsPrefix}{orderId}";
            var cachedOrder = await _cacheService.GetAsync<Order>(cacheKey);

            if (cachedOrder is not null)
            {
                var cacheResult = _mapper.Map<OrderReadViewModel>(cachedOrder);
                return Result<OrderReadViewModel>.Success(cacheResult);
            }

            var order = await _unitOfWork.GetRepo<Order>().GetByIdAsync(orderId);

            if (order is null)
                return Result<OrderReadViewModel>.Failure("ORDER_NOT_FOUND", "Order not found");

            await _cacheService.SetAsync(cacheKey, order, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<OrderReadViewModel>(order);
            return Result<OrderReadViewModel>.Success(result);
        }

        // Analytics
        public async Task<Result<decimal>> GetTotalOrderAmountByUserIdAsync(int userId)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>()
                .FindAsync(x => x.UserId == userId && x.OrderStatus == OrderStatus.Completed);

            if (!allOrders.Any())
                return Result<decimal>.Success(0);

            decimal total = allOrders.Sum(o => o.TotalAmount);
            return Result<decimal>.Success(total);
        }

        public async Task<Result<int>> GetOrderCountByStatusAsync(OrderStatus status)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>().FindAsync(x => x.OrderStatus == status);
            var total = allOrders.Count();
            return Result<int>.Success(total);
        }

        public async Task<Result<decimal>> GetTotalRevenueAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var allOrders = await _unitOfWork.GetRepo<Order>().GetAllAsync();

            var completedOrders = allOrders.Where(o => o.OrderStatus == OrderStatus.Completed);

            if (startDate.HasValue)
                completedOrders = completedOrders.Where(o => o.OrderDate >= startDate.Value);

            if (endDate.HasValue)
                completedOrders = completedOrders.Where(o => o.OrderDate <= endDate.Value);

            decimal totalRevenue = completedOrders.Sum(o => o.TotalAmount);
            return Result<decimal>.Success(totalRevenue);
        }
    }
}