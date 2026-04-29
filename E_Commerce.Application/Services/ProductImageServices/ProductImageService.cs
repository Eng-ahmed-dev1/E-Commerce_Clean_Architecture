namespace E_Commerce.Application
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string AllProductImagesCacheKey = "all_product_images";
        private const string ProductImageCacheKeyPrefix = "product_image_";
        private const string ProductImagesByProductCachePrefix = "product_images_by_product_";
        private const string PrimaryImageCachePrefix = "primary_image_";

        public ProductImageService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        // CRUD Operations
        public async Task<Result<IEnumerable<ProductImageReadViewModel>>> GetAllAsync()
        {
            var cachedImages = await _cacheService.GetAsync<IEnumerable<ProductImage>>(AllProductImagesCacheKey);

            if (cachedImages != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductImageReadViewModel>>(cachedImages);
                return Result<IEnumerable<ProductImageReadViewModel>>.Success(cachedResult);
            }

            var images = await _unitOfWork.GetRepo<ProductImage>().GetAllAsync();

            await _cacheService.SetAsync(AllProductImagesCacheKey, images, TimeSpan.FromMinutes(30));

            var allImages = _mapper.Map<IEnumerable<ProductImageReadViewModel>>(images);
            return Result<IEnumerable<ProductImageReadViewModel>>.Success(allImages);
        }

        public async Task<Result<ProductImageReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{ProductImageCacheKeyPrefix}{id}";
            var cachedImage = await _cacheService.GetAsync<ProductImage>(cacheKey);

            if (cachedImage is not null)
            {
                var cacheResult = _mapper.Map<ProductImageReadViewModel>(cachedImage);
                return Result<ProductImageReadViewModel>.Success(cacheResult);
            }

            var img = await _unitOfWork.GetRepo<ProductImage>().GetByIdAsync(id);

            if (img is null)
                return Result<ProductImageReadViewModel>.Failure("IMAGE_NOT_FOUND", "Image not found");

            await _cacheService.SetAsync(cacheKey, img, TimeSpan.FromHours(1));

            var result = _mapper.Map<ProductImageReadViewModel>(img);
            return Result<ProductImageReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(ProductImageCreateViewModel model)
        {
            var img = _mapper.Map<ProductImage>(model);

            await _unitOfWork.GetRepo<ProductImage>().AddAsync(img);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductImagesCacheKey);
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{img.ProductId}");
            await _cacheService.RemoveAsync($"{PrimaryImageCachePrefix}{img.ProductId}");

            return Result<int>.Success(img.ProductImageId);
        }

        public async Task<Result<bool>> UpdateAsync(ProductImageUpdateViewModel model)
        {
            var image = await _unitOfWork.GetRepo<ProductImage>().GetByIdAsync(model.ProductImageId);

            if (image is null)
                return Result<bool>.Failure("IMAGE_NOT_FOUND", "Image not found");

            _mapper.Map(model, image);

            _unitOfWork.GetRepo<ProductImage>().Update(image);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductImagesCacheKey);
            await _cacheService.RemoveAsync($"{ProductImageCacheKeyPrefix}{model.ProductImageId}");
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{image.ProductId}");
            await _cacheService.RemoveAsync($"{PrimaryImageCachePrefix}{image.ProductId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteByIdAsync(int id)
        {
            var img = await _unitOfWork.GetRepo<ProductImage>().GetByIdAsync(id);

            if (img is null)
                return Result<bool>.Failure("IMAGE_NOT_FOUND", "Image not found");

            _unitOfWork.GetRepo<ProductImage>().Delete(img);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductImagesCacheKey);
            await _cacheService.RemoveAsync($"{ProductImageCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{img.ProductId}");
            await _cacheService.RemoveAsync($"{PrimaryImageCachePrefix}{img.ProductId}");

            return Result<bool>.Success(true);
        }

        // Custom Methods with Cache
        public async Task<Result<IEnumerable<ProductImageReadViewModel>>> GetImagesByProductIdAsync(int productId)
        {
            string cacheKey = $"{ProductImagesByProductCachePrefix}{productId}";
            var cachedImages = await _cacheService.GetAsync<IEnumerable<ProductImage>>(cacheKey);

            if (cachedImages != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ProductImageReadViewModel>>(cachedImages);
                return Result<IEnumerable<ProductImageReadViewModel>>.Success(cachedResult);
            }

            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId);

            if (!images.Any())
                return Result<IEnumerable<ProductImageReadViewModel>>.Failure("NO_IMAGES_FOUND", "No images found for this product");

            await _cacheService.SetAsync(cacheKey, images, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<IEnumerable<ProductImageReadViewModel>>(images);
            return Result<IEnumerable<ProductImageReadViewModel>>.Success(result);
        }

        public async Task<Result<ProductImageReadViewModel>> GetPrimaryImageByProductIdAsync(int productId)
        {
            string cacheKey = $"{PrimaryImageCachePrefix}{productId}";
            var cachedImage = await _cacheService.GetAsync<ProductImage>(cacheKey);

            if (cachedImage is not null)
            {
                var cacheResult = _mapper.Map<ProductImageReadViewModel>(cachedImage);
                return Result<ProductImageReadViewModel>.Success(cacheResult);
            }

            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId && img.IsPrimary == true);

            var primaryImage = images.FirstOrDefault();

            if (primaryImage is null)
            {
                // If no primary image, get the first image
                var allImages = await _unitOfWork.GetRepo<ProductImage>()
                    .FindAsync(img => img.ProductId == productId);
                primaryImage = allImages.OrderBy(img => img.DisplayOrder).FirstOrDefault();
            }

            if (primaryImage is null)
                return Result<ProductImageReadViewModel>.Failure("NO_IMAGE_FOUND", "No images found for this product");

            await _cacheService.SetAsync(cacheKey, primaryImage, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<ProductImageReadViewModel>(primaryImage);
            return Result<ProductImageReadViewModel>.Success(result);
        }

        public async Task<Result<bool>> SetAsPrimaryAsync(int imageId, int productId)
        {
            // Reset all images for this product to not primary
            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId);

            foreach (var img in images)
            {
                img.IsPrimary = false;
                _unitOfWork.GetRepo<ProductImage>().Update(img);
            }

            // Set the selected image as primary
            var primaryImage = await _unitOfWork.GetRepo<ProductImage>().GetByIdAsync(imageId);

            if (primaryImage is null)
                return Result<bool>.Failure("IMAGE_NOT_FOUND", "Image not found");

            if (primaryImage.ProductId != productId)
                return Result<bool>.Failure("IMAGE_NOT_BELONGS_TO_PRODUCT", "Image does not belong to this product");

            primaryImage.IsPrimary = true;
            _unitOfWork.GetRepo<ProductImage>().Update(primaryImage);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{productId}");
            await _cacheService.RemoveAsync($"{PrimaryImageCachePrefix}{productId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteByProductIdAsync(int productId)
        {
            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId);

            if (!images.Any())
                return Result<bool>.Failure("NO_IMAGES_FOUND", "No images found for this product");

            foreach (var img in images)
            {
                _unitOfWork.GetRepo<ProductImage>().Delete(img);
            }

            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllProductImagesCacheKey);
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{productId}");
            await _cacheService.RemoveAsync($"{PrimaryImageCachePrefix}{productId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ReorderImagesAsync(int productId, List<int> imageIds)
        {
            if (imageIds is null || !imageIds.Any())
                return Result<bool>.Failure("INVALID_IMAGE_IDS", "Image IDs list is empty");

            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId);

            if (!images.Any())
                return Result<bool>.Failure("NO_IMAGES_FOUND", "No images found for this product");

            // Update display order based on the list order
            int displayOrder = 1;
            foreach (var imageId in imageIds)
            {
                var image = images.FirstOrDefault(img => img.ProductImageId == imageId);
                if (image is not null)
                {
                    image.DisplayOrder = displayOrder++;
                    _unitOfWork.GetRepo<ProductImage>().Update(image);
                }
            }

            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync($"{ProductImagesByProductCachePrefix}{productId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<int>> GetImageCountByProductIdAsync(int productId)
        {
            var images = await _unitOfWork.GetRepo<ProductImage>()
                .FindAsync(img => img.ProductId == productId);

            var count = images.Count();
            return Result<int>.Success(count);
        }
    }
}