namespace E_Commerce.Application
{
    public class CartItemService : ICartItemService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string AllCartItemsCacheKey = "all_cart_items";
        private const string CartItemCacheKeyPrefix = "cart_item_";
        private const string CartItemsByCartCachePrefix = "cart_items_by_cart_";

        public CartItemService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<CartItemReadViewModel>>> GetAllAsync()
        {
            var cachedCartItems = await _cacheService.GetAsync<IEnumerable<CartItem>>(AllCartItemsCacheKey);

            if (cachedCartItems != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<CartItemReadViewModel>>(cachedCartItems);
                return Result<IEnumerable<CartItemReadViewModel>>.Success(cachedResult);
            }

            var cartItems = await _unitOfWork.GetRepo<CartItem>().GetAllAsync();

            await _cacheService.SetAsync(AllCartItemsCacheKey, cartItems, TimeSpan.FromMinutes(10));

            var result = _mapper.Map<IEnumerable<CartItemReadViewModel>>(cartItems);
            return Result<IEnumerable<CartItemReadViewModel>>.Success(result);
        }

        public async Task<Result<CartItemReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{CartItemCacheKeyPrefix}{id}";
            var cachedCartItem = await _cacheService.GetAsync<CartItem>(cacheKey);

            if (cachedCartItem is not null)
            {
                var cacheResult = _mapper.Map<CartItemReadViewModel>(cachedCartItem);
                return Result<CartItemReadViewModel>.Success(cacheResult);
            }

            var cartItem = await _unitOfWork.GetRepo<CartItem>().GetByIdAsync(id);

            if (cartItem is null)
                return Result<CartItemReadViewModel>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found");

            await _cacheService.SetAsync(cacheKey, cartItem, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<CartItemReadViewModel>(cartItem);
            return Result<CartItemReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(CartItemCreateViewModel model)
        {
            var cartItem = _mapper.Map<CartItem>(model);

            await _unitOfWork.GetRepo<CartItem>().AddAsync(cartItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCartItemsCacheKey);
            await _cacheService.RemoveAsync($"{CartItemsByCartCachePrefix}{cartItem.CartId}");

            return Result<int>.Success(cartItem.CartItemId);
        }

        public async Task<Result<bool>> UpdateAsync(CartItemUpdateViewModel model)
        {
            var cartItem = await _unitOfWork.GetRepo<CartItem>().GetByIdAsync(model.CartItemId);

            if (cartItem is null)
                return Result<bool>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found");

            _mapper.Map(model, cartItem);

            _unitOfWork.GetRepo<CartItem>().Update(cartItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCartItemsCacheKey);
            await _cacheService.RemoveAsync($"{CartItemCacheKeyPrefix}{model.CartItemId}");
            await _cacheService.RemoveAsync($"{CartItemsByCartCachePrefix}{cartItem.CartId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var cartItem = await _unitOfWork.GetRepo<CartItem>().GetByIdAsync(id);

            if (cartItem is null)
                return Result<bool>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found");

            _unitOfWork.GetRepo<CartItem>().Delete(cartItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCartItemsCacheKey);
            await _cacheService.RemoveAsync($"{CartItemCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{CartItemsByCartCachePrefix}{cartItem.CartId}");

            return Result<bool>.Success(true);
        }

        // Custom Methods with Cache
        public async Task<Result<IEnumerable<CartItemReadViewModel>>> GetCartItemsByCartIdAsync(int cartId)
        {
            string cacheKey = $"{CartItemsByCartCachePrefix}{cartId}";
            var cachedCartItems = await _cacheService.GetAsync<IEnumerable<CartItem>>(cacheKey);

            if (cachedCartItems != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<CartItemReadViewModel>>(cachedCartItems);
                return Result<IEnumerable<CartItemReadViewModel>>.Success(cachedResult);
            }

            var cartItems = await _unitOfWork.GetRepo<CartItem>().FindAsync(ci => ci.CartId == cartId);

            if (!cartItems.Any())
                return Result<IEnumerable<CartItemReadViewModel>>.Failure("CART_ITEMS_NOT_FOUND", "No items found in this cart");

            await _cacheService.SetAsync(cacheKey, cartItems, TimeSpan.FromMinutes(10));

            var result = _mapper.Map<IEnumerable<CartItemReadViewModel>>(cartItems);
            return Result<IEnumerable<CartItemReadViewModel>>.Success(result);
        }

        public async Task<Result<decimal>> GetCartItemTotalAsync(int cartItemId)
        {
            var cartItem = await _unitOfWork.GetRepo<CartItem>().GetByIdAsync(cartItemId);

            if (cartItem is null)
                return Result<decimal>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(cartItem.ProductId);

            if (product is null)
                return Result<decimal>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            decimal total = product.Price * cartItem.Quantity;
            return Result<decimal>.Success(total);
        }
    }
}