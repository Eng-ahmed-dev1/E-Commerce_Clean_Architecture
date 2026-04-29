namespace E_Commerce.Application
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // cache keys 
        private const string AllProductsCacheKey = "all_products";
        private const string ProductCacheKeyPrefix = "product_";
        private const string CategoryProductsCacheKeyPrefix = "category_products_";
        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetAllAsync()
        {
            var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(AllProductsCacheKey);

            if (cachedProducts != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductReadViewModel>>(cachedProducts);
                return Result<IEnumerable<ProductReadViewModel>>.Success(cachedResult);
            }

            var products = await _unitOfWork.GetRepo<Product>().GetAllAsync();

            await _cacheService.SetAsync(AllProductsCacheKey, products, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<ProductReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{ProductCacheKeyPrefix}{id}";

            var cachedProduct = await _cacheService.GetAsync<Product>(cacheKey);

            if (cachedProduct is not null)
            {
                var cacheResult = _mapper.Map<ProductReadViewModel>(cachedProduct);
                return Result<ProductReadViewModel>.Success(cacheResult);
            }

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(id);

            if (product is null)
                return Result<ProductReadViewModel>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            await _cacheService.SetAsync(cacheKey, product, TimeSpan.FromHours(1));

            var result = _mapper.Map<ProductReadViewModel>(product);

            return Result<ProductReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(ProductCreateViewModel model)
        {
            var product = _mapper.Map<Product>(model);
            product.CreatedAt = DateTime.UtcNow;

            await _unitOfWork.GetRepo<Product>().AddAsync(product);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");

            if (product.IsFeatured)
                await _cacheService.RemoveAsync("featured_products");

            if (product.DiscountPrice.HasValue && product.DiscountPrice < product.Price)
                await _cacheService.RemoveAsync("products_on_sale");

            return Result<int>.Success(product.ProductId);
        }

        public async Task<Result<bool>> UpdateAsync(ProductUpdateViewModel model)
        {
            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(model.ProductId);

            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            _mapper.Map(model, product);
            product.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.GetRepo<Product>().Update(product);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{ProductCacheKeyPrefix}{model.ProductId}");
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");

            await _cacheService.RemoveAsync("featured_products");
            await _cacheService.RemoveAsync("products_on_sale");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(id);

            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            _unitOfWork.GetRepo<Product>().Delete(product);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{ProductCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");

            if (product.IsFeatured)
                await _cacheService.RemoveAsync("featured_products");

            if (product.DiscountPrice.HasValue && product.DiscountPrice < product.Price)
                await _cacheService.RemoveAsync("products_on_sale");

            return Result<bool>.Success(true);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsByCategoryIdAsync(int categoryId)
        {
            string cacheKey = $"{CategoryProductsCacheKeyPrefix}{categoryId}";

            var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);

            if (cachedProducts != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductReadViewModel>>(cachedProducts);
                return Result<IEnumerable<ProductReadViewModel>>.Success(cachedResult);
            }

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(x => x.CategoryId == categoryId);

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("PRODUCTS_NOT_FOUND", "Products not found");

            await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return Result<IEnumerable<ProductReadViewModel>>.Failure("INVALID_SEARCH_TERM", "Search term is required");

            searchTerm = searchTerm.Trim().ToLower();
            string cacheKey = $"search_{searchTerm}";

            var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);

            if (cachedProducts != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductReadViewModel>>(cachedProducts);
                return Result<IEnumerable<ProductReadViewModel>>.Success(cachedResult);
            }

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(x =>
                x.IsActive &&
                x.StockQuantity > 0 &&
                (
                    x.Name.ToLower().Contains(searchTerm) ||
                    x.Description.ToLower().Contains(searchTerm) ||
                    x.SKU.ToLower().Contains(searchTerm) ||
                    (x.Category != null && x.Category.Name.ToLower().Contains(searchTerm))
                )
            );

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("PRODUCTS_NOT_FOUND", "No products found");

            await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(10));

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }
        public async Task<Result<IEnumerable<ProductReadViewModel>>> AdvancedSearchAsync(
            string searchTerm = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            string categoryName = null,
            bool? isFeatured = null)
        {
            var products = await _unitOfWork.GetRepo<Product>().GetAllAsync();

            var query = products.Where(x => x.IsActive && x.StockQuantity > 0);

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(x =>
                    x.Name.ToLower().Contains(searchTerm) ||
                    x.Description.ToLower().Contains(searchTerm) ||
                    x.SKU.ToLower().Contains(searchTerm) ||
                    (x.Category != null && x.Category.Name.ToLower().Contains(searchTerm))
                );
            }

            if (minPrice.HasValue)
                query = query.Where(x => x.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(x => x.Price <= maxPrice.Value);

            if (!string.IsNullOrWhiteSpace(categoryName))
            {
                categoryName = categoryName.Trim().ToLower();
                query = query.Where(x => x.Category != null && x.Category.Name.ToLower() == categoryName);
            }

            if (isFeatured.HasValue)
                query = query.Where(x => x.IsFeatured == isFeatured.Value);

            var filteredProducts = query.ToList();

            if (!filteredProducts.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("PRODUCTS_NOT_FOUND", "No products found");

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(filteredProducts);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetFeaturedProductsAsync()
        {
            const string cacheKey = "featured_products";

            var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);

            if (cachedProducts != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductReadViewModel>>(cachedProducts);
                return Result<IEnumerable<ProductReadViewModel>>.Success(cachedResult);
            }

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(x => x.IsFeatured == true);

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("PRODUCTS_NOT_FOUND", "No featured products found");

            await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsOnSaleAsync()
        {
            const string cacheKey = "products_on_sale";

            var cachedProducts = await _cacheService.GetAsync<IEnumerable<Product>>(cacheKey);

            if (cachedProducts != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductReadViewModel>>(cachedProducts);
                return Result<IEnumerable<ProductReadViewModel>>.Success(cachedResult);
            }

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(
                x => x.DiscountPrice.HasValue &&
                x.DiscountPrice < x.Price &&
                x.IsActive &&
                x.StockQuantity > 0
            );

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("NO_SALE_PRODUCTS", "No products on sale found");

            await _cacheService.SetAsync(cacheKey, products, TimeSpan.FromMinutes(15));

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<bool>> UpdateStockAsync(int productId, int quantity)
        {
            if (quantity < 0)
                return Result<bool>.Failure("INVALID_QUANTITY", "Quantity cannot be negative");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(productId);
            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            product.StockQuantity = quantity;
            _unitOfWork.GetRepo<Product>().Update(product);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{ProductCacheKeyPrefix}{productId}");
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");

            if (product.DiscountPrice.HasValue && product.DiscountPrice < product.Price)
                await _cacheService.RemoveAsync("products_on_sale");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ReduceStockAsync(int productId, int quantity)
        {
            if (quantity <= 0)
                return Result<bool>.Failure("INVALID_QUANTITY", "Quantity must be greater than zero");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(productId);
            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            if (product.StockQuantity < quantity)
                return Result<bool>.Failure("INSUFFICIENT_STOCK", $"Cannot reduce stock. Only {product.StockQuantity} items available");

            product.StockQuantity -= quantity;
            _unitOfWork.GetRepo<Product>().Update(product);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{ProductCacheKeyPrefix}{productId}");
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");
            if (product.IsFeatured)
                await _cacheService.RemoveAsync("featured_products");

            if (product.DiscountPrice.HasValue && product.DiscountPrice < product.Price)
                await _cacheService.RemoveAsync("products_on_sale");
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> IncreaseStockAsync(int productId, int quantity)
        {
            if (quantity <= 0)
                return Result<bool>.Failure("INVALID_QUANTITY", "Quantity must be greater than zero");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(productId);
            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            product.StockQuantity += quantity;
            _unitOfWork.GetRepo<Product>().Update(product);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllProductsCacheKey);
            await _cacheService.RemoveAsync($"{ProductCacheKeyPrefix}{productId}");
            await _cacheService.RemoveAsync($"{CategoryProductsCacheKeyPrefix}{product.CategoryId}");
            if (product.IsFeatured)
                await _cacheService.RemoveAsync("featured_products");

            if (product.DiscountPrice.HasValue && product.DiscountPrice < product.Price)
                await _cacheService.RemoveAsync("products_on_sale");
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> CheckStockAvailabilityAsync(int productId, int requestedQuantity)
        {
            if (requestedQuantity <= 0)
                return Result<bool>.Failure("INVALID_QUANTITY", "Requested quantity must be greater than zero");

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(productId);

            if (product is null)
                return Result<bool>.Failure("PRODUCT_NOT_FOUND", "Product not found");

            if (requestedQuantity > product.StockQuantity)
                return Result<bool>.Failure("INSUFFICIENT_STOCK", $"Only {product.StockQuantity} items available in stock");

            return Result<bool>.Success(true);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetProductsByPriceRangeAsync(decimal minPrice, decimal maxPrice)
        {
            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p => p.Price >= minPrice && p.Price <= maxPrice);
            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("PRODUCTS_NOT_FOUND", "No products found");
            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetNewArrivalsAsync(int days = 30)
        {
            //We make the value negative because we need to subtract the initial days from the actual day.
            var cutoffDate = DateTime.UtcNow.AddDays(-days);

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p =>
                p.CreatedAt >= cutoffDate &&
                p.IsActive &&
                p.StockQuantity > 0
            );

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("NO_NEW_PRODUCTS", "No new arrivals found");

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products.OrderByDescending(p => p.CreatedAt));
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ProductReadViewModel>>> GetTopSellingProductsAsync(int count = 10)
        {
            var orderItems = await _unitOfWork.GetRepo<OrderItem>().GetAllAsync();

            var topProductIds = orderItems
                .GroupBy(oi => oi.ProductId)
                .OrderByDescending(g => g.Sum(oi => oi.Quantity))
                .Take(count)
                .Select(g => g.Key)
                .ToList();

            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p => topProductIds.Contains(p.ProductId));

            if (!products.Any())
                return Result<IEnumerable<ProductReadViewModel>>.Failure("NO_TOP_PRODUCTS", "No top selling products found");

            var result = _mapper.Map<IEnumerable<ProductReadViewModel>>(products);
            return Result<IEnumerable<ProductReadViewModel>>.Success(result);
        }

        public async Task<Result<int>> GetProductCountByCategoryAsync(int categoryId)
        {
            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p => p.CategoryId == categoryId);
            var count = products.Count();
            return Result<int>.Success(count);
        }

        public async Task<Result<int>> GetOutOfStockProductsCountAsync()
        {
            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p => p.StockQuantity == 0);
            var count = products.Count();
            return Result<int>.Success(count);
        }

        public async Task<Result<int>> GetLowStockProductsCountAsync(int threshold = 10)
        {
            var products = await _unitOfWork.GetRepo<Product>().FindAsync(p => p.StockQuantity <= threshold && p.StockQuantity > 0);
            var count = products.Count();
            return Result<int>.Success(count);
        }
    }
}