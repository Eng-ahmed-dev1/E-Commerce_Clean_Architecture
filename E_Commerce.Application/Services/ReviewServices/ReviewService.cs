namespace E_Commerce.Application
{
    public class ReviewService : IReviewService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        // ✅ Cache Keys
        private const string AllReviewsCacheKey = "all_reviews";
        private const string ReviewCacheKeyPrefix = "review_";
        private const string ProductReviewsCachePrefix = "product_reviews_";
        private const string UserReviewsCachePrefix = "user_reviews_";


        public ReviewService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }



        public async Task<Result<int>> CreateAsync(int userId, ReviewCreateViewModel model)
        {

            var product = await _unitOfWork.GetRepo<Product>().GetByIdAsync(model.ProductId);
            if (product is null)
                return Result<int>.Failure("PRODUCT_NOT_FOUND", "Product not found");


            var existingReviews = await _unitOfWork.GetRepo<Review>().FindAsync(
                r => r.UserId == userId && r.ProductId == model.ProductId
            );

            if (existingReviews.Any())
                return Result<int>.Failure("ALREADY_REVIEWED", "You already reviewed this product");

            var review = _mapper.Map<Review>(model);
            review.UserId = userId;
            review.CreatedAt = DateTime.UtcNow;
            review.IsVerifiedPurchase = false;

            await _unitOfWork.GetRepo<Review>().AddAsync(review);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllReviewsCacheKey);
            await _cacheService.RemoveAsync($"{ProductReviewsCachePrefix}{model.ProductId}");
            await _cacheService.RemoveAsync($"{UserReviewsCachePrefix}{userId}");

            return Result<int>.Success(review.ReviewId);
        }

        public async Task<Result<ReviewReadViewModel>> GetByIdAsync(int reviewId)
        {
            string cacheKey = $"{ReviewCacheKeyPrefix}{reviewId}";
            var cachedReview = await _cacheService.GetAsync<Review>(cacheKey);

            if (cachedReview is not null)
            {
                var cacheResult = _mapper.Map<ReviewReadViewModel>(cachedReview);
                return Result<ReviewReadViewModel>.Success(cacheResult);
            }

            var review = await _unitOfWork.GetRepo<Review>().GetByIdAsync(reviewId);

            if (review is null)
                return Result<ReviewReadViewModel>.Failure("REVIEW_NOT_FOUND", "Review not found");

            await _cacheService.SetAsync(cacheKey, review, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<ReviewReadViewModel>(review);
            return Result<ReviewReadViewModel>.Success(result);
        }

        public async Task<Result<IEnumerable<ReviewReadViewModel>>> GetProductReviewsAsync(int productId)
        {
            string cacheKey = $"{ProductReviewsCachePrefix}{productId}";
            var cachedReviews = await _cacheService.GetAsync<IEnumerable<Review>>(cacheKey);

            if (cachedReviews != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ReviewReadViewModel>>(cachedReviews);
                return Result<IEnumerable<ReviewReadViewModel>>.Success(cachedResult);
            }

            var reviews = await _unitOfWork.GetRepo<Review>().FindAsync(
                r => r.ProductId == productId,
                r => r.User
            );

            await _cacheService.SetAsync(cacheKey, reviews, TimeSpan.FromMinutes(20));

            var result = _mapper.Map<IEnumerable<ReviewReadViewModel>>(reviews);
            return Result<IEnumerable<ReviewReadViewModel>>.Success(result);
        }

        public async Task<Result<IEnumerable<ReviewReadViewModel>>> GetUserReviewsAsync(int userId)
        {
            string cacheKey = $"{UserReviewsCachePrefix}{userId}";
            var cachedReviews = await _cacheService.GetAsync<IEnumerable<Review>>(cacheKey);

            if (cachedReviews != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<ReviewReadViewModel>>(cachedReviews);
                return Result<IEnumerable<ReviewReadViewModel>>.Success(cachedResult);
            }

            var reviews = await _unitOfWork.GetRepo<Review>().FindAsync(
                r => r.UserId == userId,
                r => r.Product
            );

            await _cacheService.SetAsync(cacheKey, reviews, TimeSpan.FromMinutes(20));

            var result = _mapper.Map<IEnumerable<ReviewReadViewModel>>(reviews);
            return Result<IEnumerable<ReviewReadViewModel>>.Success(result);
        }

        public async Task<Result<bool>> UpdateAsync(ReviewUpdateViewModel model)
        {
            var review = await _unitOfWork.GetRepo<Review>().GetByIdAsync(model.ReviewId);

            if (review is null)
                return Result<bool>.Failure("REVIEW_NOT_FOUND", "Review not found");

            _mapper.Map(model, review);

            _unitOfWork.GetRepo<Review>().Update(review);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllReviewsCacheKey);
            await _cacheService.RemoveAsync($"{ReviewCacheKeyPrefix}{model.ReviewId}");
            await _cacheService.RemoveAsync($"{ProductReviewsCachePrefix}{review.ProductId}");
            await _cacheService.RemoveAsync($"{UserReviewsCachePrefix}{review.UserId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int reviewId)
        {
            var review = await _unitOfWork.GetRepo<Review>().GetByIdAsync(reviewId);

            if (review is null)
                return Result<bool>.Failure("REVIEW_NOT_FOUND", "Review not found");

            _unitOfWork.GetRepo<Review>().Delete(review);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllReviewsCacheKey);
            await _cacheService.RemoveAsync($"{ReviewCacheKeyPrefix}{reviewId}");
            await _cacheService.RemoveAsync($"{ProductReviewsCachePrefix}{review.ProductId}");
            await _cacheService.RemoveAsync($"{UserReviewsCachePrefix}{review.UserId}");

            return Result<bool>.Success(true);
        }
    }
}