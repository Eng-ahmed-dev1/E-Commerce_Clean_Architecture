namespace E_Commerce.Application
{
    public class WishlistService : IWishlistService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        private const string AllWishlistsCacheKey = "all_wishlists";
        private const string WishlistCacheKeyPrefix = "wishlist_";
        private const string UserWishlistCachePrefix = "user_wishlist_";

        public WishlistService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        public async Task<Result<int>> AddToWishlistAsync(int userId, int productId)
        {
            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(productId);
            if (product is null)
                return Result<int>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            var existingWishlist = await _unitOfWork.GetRepo<Wishlist>().FindAsync(
                w => w.UserId == userId && w.ProductId == productId
            );

            if (existingWishlist.Any())
                return Result<int>.Failure("ALREADY_IN_WISHLIST", "Product already in wishlist");

            var wishlistItem = new Wishlist
            {
                UserId = userId,
                ProductId = productId,
                AddedAt = DateTime.UtcNow  
            };

            await _unitOfWork.GetRepo<Wishlist>().AddAsync(wishlistItem);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllWishlistsCacheKey);
            await _cacheService.RemoveAsync($"{UserWishlistCachePrefix}{userId}");

            return Result<int>.Success(wishlistItem.WishlistId);
        }

        public async Task<Result<IEnumerable<WishlistReadViewModel>>> GetUserWishlistAsync(int userId)
        {
            string cacheKey = $"{UserWishlistCachePrefix}{userId}";
            var cachedWishlist = await _cacheService.GetAsync<IEnumerable<Wishlist>>(cacheKey);

            if (cachedWishlist != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<WishlistReadViewModel>>(cachedWishlist);
                return Result<IEnumerable<WishlistReadViewModel>>.Success(cachedResult);
            }

            var wishlistItems = await _unitOfWork.GetRepo<Wishlist>().FindAsync(
                w => w.UserId == userId,
                w => w.Product
            );

            await _cacheService.SetAsync(cacheKey, wishlistItems, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<IEnumerable<WishlistReadViewModel>>(wishlistItems);
            return Result<IEnumerable<WishlistReadViewModel>>.Success(result);
        }

        public async Task<Result<bool>> RemoveFromWishlistAsync(int wishlistId)
        {
            var wishlistItem = await _unitOfWork.GetRepo<Wishlist>().GetByIdAsync(wishlistId);

            if (wishlistItem is null)
                return Result<bool>.Failure("WISHLIST_ITEM_NOT_FOUND", "Wishlist item not found");

            _unitOfWork.GetRepo<Wishlist>().Delete(wishlistItem);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllWishlistsCacheKey);
            await _cacheService.RemoveAsync($"{WishlistCacheKeyPrefix}{wishlistId}");
            await _cacheService.RemoveAsync($"{UserWishlistCachePrefix}{wishlistItem.UserId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ClearWishlistAsync(int userId)
        {
            var wishlistItems = await _unitOfWork.GetRepo<Wishlist>().FindAsync(
                w => w.UserId == userId
            );

            if (!wishlistItems.Any())
                return Result<bool>.Failure("WISHLIST_EMPTY", "Wishlist is already empty");

            foreach (var item in wishlistItems)
            {
                _unitOfWork.GetRepo<Wishlist>().Delete(item);
            }

            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllWishlistsCacheKey);
            await _cacheService.RemoveAsync($"{UserWishlistCachePrefix}{userId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> IsInWishlistAsync(int userId, int productId)
        {
            string cacheKey = $"{UserWishlistCachePrefix}{userId}";
            var cachedWishlist = await _cacheService.GetAsync<IEnumerable<Wishlist>>(cacheKey);

            if (cachedWishlist != null)
            {
                var isInCache = cachedWishlist.Any(w => w.ProductId == productId);
                return Result<bool>.Success(isInCache);
            }

            var wishlistItem = await _unitOfWork.GetRepo<Wishlist>().FindAsync(
                w => w.UserId == userId && w.ProductId == productId
            );

            var isInWishlist = wishlistItem.Any();
            return Result<bool>.Success(isInWishlist);
        }
    }
}