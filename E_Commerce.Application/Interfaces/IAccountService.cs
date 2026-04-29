namespace E_Commerce.Application
{
    public interface IAccountService
    {
        // Authentication Management 
        Task<Result<SignInResult>> LoginAsync(LoginViewModel model);
        Task<Result<IdentityResult>> RegisterAsync(RegisterViewModel model);
        Task Logout();

        // User Management 
        Task<Result<UserInfoViewModel>> GetUserInfoById(string userid);
        Task<Result<IdentityResult>> ChangePasswordAsync(string userid, ChangePasswordViewModel model);

        // User Roles 
        Task<Result<IEnumerable<string>>> GetUserRolesAsync(string userid);
        Task<Result<bool>> IsInRoleAsync(string userId, string roleName);
        Task<Result<IdentityResult>> AddUserToRoleAsync(string userId, string roleName);
        Task<Result<IdentityResult>> RemoveUserFromRoleAsync(string userId, string roleName);

        // Find Duplicated Data
        Task<Result<bool>> IsEmailExistsAsync(string email);
        Task<Result<bool>> IsUserNameExistsAsync(string username);
    }
}