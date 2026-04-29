namespace E_Commerce.Application
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;

        private const string AllCategoriesCacheKey = "all_categories";
        private const string CategoryCacheKeyPrefix = "category_";

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cache)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cache;
        }
        public async Task<Result<IEnumerable<CategoryReadViewModel>>> GetAllAsync()
        {
            var cachedCategories = await _cacheService.GetAsync<IEnumerable<Category>>(AllCategoriesCacheKey);

            if (cachedCategories != null)
            {
                var cachedResult = _mapper.Map<IEnumerable<CategoryReadViewModel>>(cachedCategories);
                return Result<IEnumerable<CategoryReadViewModel>>.Success(cachedResult);
            }

            var categories = await _unitOfWork.GetRepo<Category>().GetAllAsync();

            await _cacheService.SetAsync(AllCategoriesCacheKey, categories, TimeSpan.FromMinutes(30));

            var result = _mapper.Map<IEnumerable<CategoryReadViewModel>>(categories);
            return Result<IEnumerable<CategoryReadViewModel>>.Success(result);
        }
        public async Task<Result<CategoryReadViewModel>> GetByIdAsync(int id)
        {
            string cacheKey = $"{CategoryCacheKeyPrefix}{id}";

            var cachedCategory = await _cacheService.GetAsync<Category>(cacheKey);

            if (cachedCategory is not null)
            {
                var cacheResult = _mapper.Map<CategoryReadViewModel>(cachedCategory);
                return Result<CategoryReadViewModel>.Success(cacheResult);
            }

            var category = await _unitOfWork.GetRepo<Category>().GetByIdAsync(id);

            if (category is null)
                return Result<CategoryReadViewModel>.Failure("CATEGORY_NOT_FOUND", "Category not found");

            await _cacheService.SetAsync(cacheKey, category, TimeSpan.FromHours(1));

            var result = _mapper.Map<CategoryReadViewModel>(category);
            return Result<CategoryReadViewModel>.Success(result);
        }

        public async Task<Result<int>> CreateCategoryAsync(CategoryCreateViewModel model)
        {
            var category = _mapper.Map<Category>(model);

            await _unitOfWork.GetRepo<Category>().AddAsync(category);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllCategoriesCacheKey);

            return Result<int>.Success(category.CategoryId);
        }

        public async Task<Result<bool>> UpdateCategoryAsync(CategoryUpdateViewModel model)
        {
            var category = await _unitOfWork.GetRepo<Category>().GetByIdAsync(model.CategoryId);

            if (category is null)
                return Result<bool>.Failure("CATEGORY_NOT_FOUND", "Category not found");

            _mapper.Map(model, category);

            _unitOfWork.GetRepo<Category>().Update(category);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllCategoriesCacheKey);
            await _cacheService.RemoveAsync($"{CategoryCacheKeyPrefix}{model.CategoryId}");

            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DeleteCategoryAsync(int id)
        {
            var category = await _unitOfWork.GetRepo<Category>().GetByIdAsync(id);

            if (category is null)
                return Result<bool>.Failure("CATEGORY_NOT_FOUND", "Category not found");

            _unitOfWork.GetRepo<Category>().Delete(category);
            await _unitOfWork.CommitAsync();

            await _cacheService.RemoveAsync(AllCategoriesCacheKey);
            await _cacheService.RemoveAsync($"{CategoryCacheKeyPrefix}{id}");

            return Result<bool>.Success(true);
        }
    }
}