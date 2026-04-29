namespace E_Commerce.Application
{
    public class CartService : ICartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string UserCartCachePrefix = "user_cart_";
        private const string CartTotalCachePrefix = "cart_total_";

        public CartService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        public async Task<Result<bool>> AddToCartAsync(CartItemCreateViewModel model, int userId)
        {
            var carts = await _unitOfWork.GetRepo<Cart>().FindAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();

            if (cart is null)
            {
                cart = new Cart { UserId = userId };
                await _unitOfWork.GetRepo<Cart>().AddAsync(cart);
                await _unitOfWork.CommitAsync();
            }

            var existingItem = cart.CartItems?.FirstOrDefault(ci => ci.ProductId == model.ProductId);

            if (existingItem is not null)
            {
                if (model.Quantity <= 0)
                    return Result<bool>.Failure("INVALID_QUANTITY", "Quantity must be greater than zero");

                existingItem.Quantity += model.Quantity;
                _unitOfWork.GetRepo<CartItem>().Update(existingItem);
            }
            else
            {
                var cartItem = _mapper.Map<CartItem>(model);
                cartItem.CartId = cart.CartId;
                await _unitOfWork.GetRepo<CartItem>().AddAsync(cartItem);
            }

            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");
            await _cacheService.RemoveAsync($"{CartTotalCachePrefix}{userId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<CartViewModel>> GetCartByUserIdAsync(int userId)
        {
            string cacheKey = $"{UserCartCachePrefix}{userId}";
            var cachedCart = await _cacheService.GetAsync<Cart>(cacheKey);

            if (cachedCart is not null)
            {
                var cacheResult = _mapper.Map<CartViewModel>(cachedCart);
                return Result<CartViewModel>.Success(cacheResult);
            }

            var carts = await _unitOfWork.GetRepo<Cart>().FindAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();

            if (cart is null)
                return Result<CartViewModel>.Failure("CART_NOT_FOUND", "Cart not found");

            await _cacheService.SetAsync(cacheKey, cart, TimeSpan.FromMinutes(10));

            var cartViewModel = _mapper.Map<CartViewModel>(cart);
            return Result<CartViewModel>.Success(cartViewModel);
        }

        public async Task<Result<bool>> UpdateQuantityAsync(CartItemUpdateViewModel model, int userId)
        {
            var cartItems = await _unitOfWork.GetRepo<CartItem>()
                .FindAsync(ci => ci.CartItemId == model.CartItemId && ci.Cart.UserId == userId);

            var cartItem = cartItems.FirstOrDefault();

            if (cartItem is null)
                return Result<bool>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found or unauthorized");

            if (model.Quantity <= 0)
                return Result<bool>.Failure("INVALID_QUANTITY", "Quantity must be greater than zero");

            cartItem.Quantity = model.Quantity;

            _unitOfWork.GetRepo<CartItem>().Update(cartItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");
            await _cacheService.RemoveAsync($"{CartTotalCachePrefix}{userId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> RemoveItemAsync(int cartItemId, int userId)
        {
            var cartItems = await _unitOfWork.GetRepo<CartItem>()
                 .FindAsync(ci => ci.CartItemId == cartItemId && ci.Cart.UserId == userId);

            var cartItem = cartItems.FirstOrDefault();

            if (cartItem is null)
                return Result<bool>.Failure("CART_ITEM_NOT_FOUND", "Cart item not found or unauthorized");

            _unitOfWork.GetRepo<CartItem>().Delete(cartItem);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");
            await _cacheService.RemoveAsync($"{CartTotalCachePrefix}{userId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ClearCartAsync(int userId)
        {
            var carts = await _unitOfWork.GetRepo<Cart>().FindAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();

            if (cart is null)
                return Result<bool>.Failure("CART_NOT_FOUND", "Cart not found");

            var cartItems = await _unitOfWork.GetRepo<CartItem>()
                .FindAsync(ci => ci.CartId == cart.CartId);

            foreach (var item in cartItems)
            {
                _unitOfWork.GetRepo<CartItem>().Delete(item);
            }

            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");
            await _cacheService.RemoveAsync($"{CartTotalCachePrefix}{userId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<CartViewModel>> ApplyCouponAsync(string couponCode, int userId)
        {
            var carts = await _unitOfWork.GetRepo<Cart>().FindAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();

            if (cart is null)
                return Result<CartViewModel>.Failure("CART_NOT_FOUND", "Cart not found");

            cart.CouponCode = couponCode;

            _unitOfWork.GetRepo<Cart>().Update(cart);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");

            var cartViewModel = _mapper.Map<CartViewModel>(cart);
            return Result<CartViewModel>.Success(cartViewModel);
        }

        public async Task<Result<CartViewModel>> RemoveCouponAsync(int userId)
        {
            var carts = await _unitOfWork.GetRepo<Cart>().FindAsync(c => c.UserId == userId);
            var cart = carts.FirstOrDefault();

            if (cart is null)
                return Result<CartViewModel>.Failure("CART_NOT_FOUND", "Cart not found");

            cart.CouponCode = null;

            _unitOfWork.GetRepo<Cart>().Update(cart);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{UserCartCachePrefix}{userId}");

            var cartViewModel = _mapper.Map<CartViewModel>(cart);
            return Result<CartViewModel>.Success(cartViewModel);
        }
    }
}