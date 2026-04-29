namespace E_Commerce.Application
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string AllOrderItemsCacheKey = "all_order_items";
        private const string OrderItemCacheKeyPrefix = "order_item_";
        private const string OrderItemsByOrderCachePrefix = "order_items_by_order_";

        public OrderItemService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<OrderItemReadViewModel>>> GetAllAsync()
        {
            var cachedOrderItems = await _cacheService.GetAsync<IEnumerable<OrderItem>>(AllOrderItemsCacheKey);

            if (cachedOrderItems != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<OrderItemReadViewModel>>(cachedOrderItems);
                return Result<IEnumerable<OrderItemReadViewModel>>.Success(cachedResult);
            }

            var allOrdersItems = await _unitOfWork.GetRepo<OrderItem>().GetAllAsync();

            await _cacheService.SetAsync(AllOrderItemsCacheKey, allOrdersItems, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<IEnumerable<OrderItemReadViewModel>>(allOrdersItems);
            return Result<IEnumerable<OrderItemReadViewModel>>.Success(result);
        }

        public async Task<Result<OrderItemReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{OrderItemCacheKeyPrefix}{id}";
            var cachedOrderItem = await _cacheService.GetAsync<OrderItem>(cacheKey);

            if (cachedOrderItem is not null)
            {
                var cacheResult = _mapper.Map<OrderItemReadViewModel>(cachedOrderItem);
                return Result<OrderItemReadViewModel>.Success(cacheResult);
            }

            var orderItem = await _unitOfWork.GetRepo<OrderItem>().GetByIdAsync(id);

            if (orderItem is null)
                return Result<OrderItemReadViewModel>.Failure("ORDER_ITEM_NOT_FOUND", "Order item not found");

            await _cacheService.SetAsync(cacheKey, orderItem, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<OrderItemReadViewModel>(orderItem);
            return Result<OrderItemReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(OrderItemCreateViewModel model)
        {
            var orderItem = _mapper.Map<OrderItem>(model);

            await _unitOfWork.GetRepo<OrderItem>().AddAsync(orderItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrderItemsCacheKey);
            await _cacheService.RemoveAsync($"{OrderItemsByOrderCachePrefix}{orderItem.OrderId}");

            return Result<int>.Success(orderItem.OrderItemId);
        }

        public async Task<Result<bool>> UpdateAsync(OrderItemUpdateViewModel model)
        {
            var orderItem = await _unitOfWork.GetRepo<OrderItem>().GetByIdAsync(model.OrderItemId);

            if (orderItem is null)
                return Result<bool>.Failure("ORDER_ITEM_NOT_FOUND", "Order item not found");

            _mapper.Map(model, orderItem);

            _unitOfWork.GetRepo<OrderItem>().Update(orderItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrderItemsCacheKey);
            await _cacheService.RemoveAsync($"{OrderItemCacheKeyPrefix}{model.OrderItemId}");
            await _cacheService.RemoveAsync($"{OrderItemsByOrderCachePrefix}{orderItem.OrderId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var orderItem = await _unitOfWork.GetRepo<OrderItem>().GetByIdAsync(id);

            if (orderItem is null)
                return Result<bool>.Failure("ORDER_ITEM_NOT_FOUND", "Order item not found");

            _unitOfWork.GetRepo<OrderItem>().Delete(orderItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllOrderItemsCacheKey);
            await _cacheService.RemoveAsync($"{OrderItemCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{OrderItemsByOrderCachePrefix}{orderItem.OrderId}");

            return Result<bool>.Success(true);
        }

        // Custom Methods with Cache
        public async Task<Result<IEnumerable<OrderItemReadViewModel>>> GetOrderItemsByOrderIdAsync(int orderId)
        {
            string cacheKey = $"{OrderItemsByOrderCachePrefix}{orderId}";
            var cachedOrderItems = await _cacheService.GetAsync<IEnumerable<OrderItem>>(cacheKey);

            if (cachedOrderItems != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<OrderItemReadViewModel>>(cachedOrderItems);
                return Result<IEnumerable<OrderItemReadViewModel>>.Success(cachedResult);
            }

            var orderItems = await _unitOfWork.GetRepo<OrderItem>().FindAsync(x => x.OrderId == orderId);

            if (!orderItems.Any())
                return Result<IEnumerable<OrderItemReadViewModel>>.Failure("NO_ORDERS_ITEMS_FOUND", "No order items found");

            await _cacheService.SetAsync(cacheKey, orderItems, TimeSpan.FromMinutes(20));

            var allOrderItems = _mapper.Map<IEnumerable<OrderItemReadViewModel>>(orderItems);
            return Result<IEnumerable<OrderItemReadViewModel>>.Success(allOrderItems);
        }

        public async Task<Result<decimal>> GetOrderItemTotalAsync(int orderItemId)
        {
            var orderItem = await _unitOfWork.GetRepo<OrderItem>().GetByIdAsync(orderItemId);

            if (orderItem is null)
                return Result<decimal>.Failure("ORDER_ITEM_NOT_FOUND", "Order item not found");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(orderItem.ProductId);

            if (product is null)
                return Result<decimal>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            decimal total = product.Price * orderItem.Quantity;
            return Result<decimal>.Success(total);
        }

        public async Task<Result<decimal>> GetOrderTotalByOrderIdAsync(int orderId)
        {
            var orderItems = await _unitOfWork.GetRepo<OrderItem>().FindAsync(x => x.OrderId == orderId);

            if (!orderItems.Any())
                return Result<decimal>.Success(0);

            var productIds = orderItems.Select(oi => oi.ProductId).ToList();
            var products = await _unitOfWork.GetRepo<Product>()
                .FindAsync(p => productIds.Contains(p.ProductId));

            decimal total = 0;
            foreach (var orderItem in orderItems)
            {
                var product = products.FirstOrDefault(p => p.ProductId == orderItem.ProductId);
                if (product is not null)
                {
                    total += product.Price * orderItem.Quantity;
                }
            }

            return Result<decimal>.Success(total);
        }

        public async Task<Result<int>> GetOrderItemCountByOrderIdAsync(int orderId)
        {
            var orderItems = await _unitOfWork.GetRepo<OrderItem>().FindAsync(x => x.OrderId == orderId);
            var count = orderItems.Count();
            return Result<int>.Success(count);
        }
    }
}