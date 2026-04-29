namespace E_Commerce.Application
{
    public interface ICouponService
    {
        // CRUD Operation
        Task<Result<IEnumerable<CouponReadViewModel>>> GetAllAsync();
        Task<Result<CouponReadViewModel>> GetByIdAsync(int id);
        Task<Result<int>> CreateAsync(CouponCreateViewModel model);
        Task<Result<bool>> UpdateAsync(CouponUpdateViewModel model);
        Task<Result<bool>> DeleteAsync(int id);

        //Custom Methods 
        Task<Result<CouponReadViewModel>> GetByCodeAsync(string code);
        Task<Result<bool>> ValidateCouponAsync(string code, decimal orderTotal);
        Task<Result<decimal>> ApplyCouponAsync(string code, decimal orderTotal);
    }
}
