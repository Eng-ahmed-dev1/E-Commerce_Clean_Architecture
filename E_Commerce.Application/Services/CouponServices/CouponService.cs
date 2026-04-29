namespace E_Commerce.Application
{
    public class CouponService : ICouponService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;
        // Cache Keys
        private const string AllCouponsCacheKey = "all_coupons";
        private const string CouponCacheKeyPrefix = "coupon_";
        private const string CouponByCodeCachePrefix = "coupon_by_code_";
        private const string ActiveCouponsCacheKey = "active_coupons";

        public CouponService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }

        public async Task<Result<IEnumerable<CouponReadViewModel>>> GetAllAsync()
        {
            var cachedCoupons = await _cacheService.GetAsync<IEnumerable<Coupon>>(AllCouponsCacheKey);

            if (cachedCoupons != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<CouponReadViewModel>>(cachedCoupons);
                return Result<IEnumerable<CouponReadViewModel>>.Success(cachedResult);
            }

            var coupons = await _unitOfWork.GetRepo<Coupon>().GetAllAsync();

            await _cacheService.SetAsync(AllCouponsCacheKey, coupons, TimeSpan.FromHours(1));

            var allCoupons = _mapper.Map<IEnumerable<CouponReadViewModel>>(coupons);
            return Result<IEnumerable<CouponReadViewModel>>.Success(allCoupons);
        }

        public async Task<Result<CouponReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{CouponCacheKeyPrefix}{id}";
            var cachedCoupon = await _cacheService.GetAsync<Coupon>(cacheKey);

            if (cachedCoupon is not null)
            {
                var cacheResult = _mapper.Map<CouponReadViewModel>(cachedCoupon);
                return Result<CouponReadViewModel>.Success(cacheResult);
            }

            var coupon = await _unitOfWork.GetRepo<Coupon>().GetByIdAsync(id);

            if (coupon is null)
                return Result<CouponReadViewModel>.Failure("COUPON_NOT_FOUND", "Coupon NOT FOUND");

            await _cacheService.SetAsync(cacheKey, coupon, TimeSpan.FromHours(2));

            var result = _mapper.Map<CouponReadViewModel>(coupon);
            return Result<CouponReadViewModel>.Success(result);
        }

        public async Task<Result<CouponReadViewModel>> GetByCodeAsync(string code)
        {
            string cacheKey = $"{CouponByCodeCachePrefix}{code.ToLower()}";
            var cachedCoupon = await _cacheService.GetAsync<Coupon>(cacheKey);

            if (cachedCoupon is not null)
            {
                var cacheResult = _mapper.Map<CouponReadViewModel>(cachedCoupon);
                return Result<CouponReadViewModel>.Success(cacheResult);
            }

            var coupons = await _unitOfWork.GetRepo<Coupon>().FindAsync(c => c.Code == code);
            var coupon = coupons.FirstOrDefault();

            if (coupon is null)
                return Result<CouponReadViewModel>.Failure("COUPON_NOT_FOUND", "Coupon NOT FOUND");

            await _cacheService.SetAsync(cacheKey, coupon, TimeSpan.FromHours(2));

            var result = _mapper.Map<CouponReadViewModel>(coupon);
            return Result<CouponReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateAsync(CouponCreateViewModel model)
        {
            var coupon = _mapper.Map<Coupon>(model);

            await _unitOfWork.GetRepo<Coupon>().AddAsync(coupon);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCouponsCacheKey);
            await _cacheService.RemoveAsync(ActiveCouponsCacheKey);

            return Result<int>.Success(coupon.CouponId);
        }

        public async Task<Result<bool>> UpdateAsync(CouponUpdateViewModel model)
        {
            var coupon = await _unitOfWork.GetRepo<Coupon>().GetByIdAsync(model.CouponId);

            if (coupon is null)
                return Result<bool>.Failure("COUPON_NOT_FOUND", "Coupon NOT FOUND");

            _mapper.Map(model, coupon);

            _unitOfWork.GetRepo<Coupon>().Update(coupon);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCouponsCacheKey);
            await _cacheService.RemoveAsync($"{CouponCacheKeyPrefix}{model.CouponId}");
            await _cacheService.RemoveAsync($"{CouponByCodeCachePrefix}{coupon.Code.ToLower()}");
            await _cacheService.RemoveAsync(ActiveCouponsCacheKey);

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteAsync(int id)
        {
            var coupon = await _unitOfWork.GetRepo<Coupon>().GetByIdAsync(id);

            if (coupon is null)
                return Result<bool>.Failure("COUPON_NOT_FOUND", "Coupon NOT FOUND");

            _unitOfWork.GetRepo<Coupon>().Delete(coupon);
            await _unitOfWork.CommitAsync();

            // Cache Invalidation
            await _cacheService.RemoveAsync(AllCouponsCacheKey);
            await _cacheService.RemoveAsync($"{CouponCacheKeyPrefix}{id}");
            await _cacheService.RemoveAsync($"{CouponByCodeCachePrefix}{coupon.Code.ToLower()}");
            await _cacheService.RemoveAsync(ActiveCouponsCacheKey);

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> ValidateCouponAsync(string code, decimal orderTotal)
        {
            var coupons = await _unitOfWork.GetRepo<Coupon>().FindAsync(c => c.Code == code);
            var coupon = coupons.FirstOrDefault();

            if (coupon is null)
                return Result<bool>.Failure("COUPON_NOT_FOUND", "Coupon NOT FOUND");

            if (!coupon.IsActive)
                return Result<bool>.Failure("COUPON_INACTIVE", "Coupon is not active");

            if (DateTime.UtcNow < coupon.StartDate)
                return Result<bool>.Failure("COUPON_NOT_STARTED", "Coupon not yet valid");

            if (DateTime.UtcNow > coupon.EndDate)
                return Result<bool>.Failure("COUPON_EXPIRED", "Coupon has expired");

            if (coupon.UsageLimit.HasValue && coupon.UsageCount >= coupon.UsageLimit.Value)
                return Result<bool>.Failure("COUPON_LIMIT_REACHED", "Coupon usage limit reached");

            if (coupon.MinimumPurchase.HasValue && orderTotal < coupon.MinimumPurchase.Value)
                return Result<bool>.Failure("MINIMUM_NOT_MET", $"Minimum purchase of {coupon.MinimumPurchase} required");

            return Result<bool>.Success(true);
        }

        public async Task<Result<decimal>> ApplyCouponAsync(string code, decimal orderTotal)
        {
            var validationResult = await ValidateCouponAsync(code, orderTotal);
            if (!validationResult.IsSuccess)
            {
                return Result<decimal>.Failure(validationResult.ErrorCode, validationResult.ErrorMessage);
            }

            var coupons = await _unitOfWork.GetRepo<Coupon>().FindAsync(c => c.Code == code);
            var coupon = coupons.FirstOrDefault();

            decimal discount = 0;

            if (coupon.DiscountType == DiscountType.Percentage)
            {
                discount = orderTotal * (coupon.DiscountValue / 100);
                if (coupon.MaximumDiscount.HasValue && discount > coupon.MaximumDiscount.Value)
                {
                    discount = coupon.MaximumDiscount.Value;
                }
            }
            else if (coupon.DiscountType == DiscountType.Fixed)
            {
                discount = coupon.DiscountValue;
            }

            return Result<decimal>.Success(discount);
        }
    }
}