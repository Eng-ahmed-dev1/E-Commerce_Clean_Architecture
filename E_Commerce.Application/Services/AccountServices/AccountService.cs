namespace E_Commerce.Application
{
    public class AccountService : IAccountService
    {
        private readonly UserManager<SystemUsers> _userManager;
        private readonly SignInManager<SystemUsers> _signInManager;
        private readonly RoleManager<IdentityRole<int>> _roleManager;
        private readonly IMapper _mapper;

        public AccountService(
            UserManager<SystemUsers> userManager,
            SignInManager<SystemUsers> signInManager,
             RoleManager<IdentityRole<int>> roleManager
,
            IMapper mapper)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        public async Task<Result<IdentityResult>> RegisterAsync(RegisterViewModel model)
        {
            if (model is null)
                return Result<IdentityResult>.Failure("InvalidModel", "No data was provided");

            if (string.IsNullOrWhiteSpace(model.Email))
                return Result<IdentityResult>.Failure("InvalidEmail", "Email is required");

            if (string.IsNullOrWhiteSpace(model.UserName))
                return Result<IdentityResult>.Failure("InvalidUsername", "Username is required");

            if (string.IsNullOrWhiteSpace(model.Password))
                return Result<IdentityResult>.Failure("InvalidPassword", "Password is required");

            var existingUserByEmail = await _userManager.FindByEmailAsync(model.Email);
            if (existingUserByEmail is not null)
                return Result<IdentityResult>.Failure("EmailExists", "Email already exists");

            var existingUserByUsername = await _userManager.FindByNameAsync(model.UserName);
            if (existingUserByUsername is not null)
                return Result<IdentityResult>.Failure("UsernameExists", "Username already exists");

            var user = _mapper.Map<SystemUsers>(model);


            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;
            user.IsDeleted = false;
            user.IsEmailVerified = false;
            user.UpdatedAt = null;
            user.LastLoginAt = null;

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);

                if (await _roleManager.RoleExistsAsync("Customer"))
                {
                    await _userManager.AddToRoleAsync(user, "Customer");
                }
            }

            return Result<IdentityResult>.Success(result);
        }

        public async Task<Result<SignInResult>> LoginAsync(LoginViewModel model)
        {
            if (model is null)
                return Result<SignInResult>.Failure("InvalidModel", "No data was provided");

            if (string.IsNullOrWhiteSpace(model.UserNameOrEmail))
                return Result<SignInResult>.Failure("InvalidCredentials", "Username or Email is required");

            if (string.IsNullOrWhiteSpace(model.Password))
                return Result<SignInResult>.Failure("InvalidPassword", "Password is required");

            SystemUsers user = null;

            if (model.UserNameOrEmail.Contains("@"))
            {
                user = await _userManager.FindByEmailAsync(model.UserNameOrEmail);
            }
            else
            {
                user = await _userManager.FindByNameAsync(model.UserNameOrEmail);
            }

            if (user is null)
                return Result<SignInResult>.Failure("UserNotFound", "Invalid username/email or password");

            if (!user.IsActive || user.IsDeleted)
                return Result<SignInResult>.Failure("AccountDisabled", "Your account has been disabled");

            var result = await _signInManager.PasswordSignInAsync(
                user.UserName,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: true);

            if (result.Succeeded)
            {
                user.LastLoginAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            return Result<SignInResult>.Success(result);
        }

        public async Task Logout()
        {
            await _signInManager.SignOutAsync();
        }

        public async Task<Result<IdentityResult>> ChangePasswordAsync(string userid, ChangePasswordViewModel model)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return Result<IdentityResult>.Failure("InvalidUserId", "User Id is required");

            if (model is null)
                return Result<IdentityResult>.Failure("InvalidModel", "No data was provided");

            if (string.IsNullOrWhiteSpace(model.CurrentPassword))
                return Result<IdentityResult>.Failure("InvalidCurrentPassword", "Current password is required");

            if (string.IsNullOrWhiteSpace(model.NewPassword))
                return Result<IdentityResult>.Failure("InvalidNewPassword", "New password is required");

            var user = await _userManager.FindByIdAsync(userid);
            if (user is null)
                return Result<IdentityResult>.Failure("UserNotFound", "User was not found");

            var identityResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);

            if (identityResult.Succeeded)
            {
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            return Result<IdentityResult>.Success(identityResult);
        }

        public async Task<Result<UserInfoViewModel>> GetUserInfoById(string userid)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return Result<UserInfoViewModel>.Failure("InvalidUserId", "User Id is required");

            var user = await _userManager.FindByIdAsync(userid);

            if (user is null)
                return Result<UserInfoViewModel>.Failure("UserNotFound", "User was not found");

            var userInfoViewModel = _mapper.Map<UserInfoViewModel>(user);

            return Result<UserInfoViewModel>.Success(userInfoViewModel);
        }

        public async Task<Result<IEnumerable<string>>> GetUserRolesAsync(string userid)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return Result<IEnumerable<string>>.Failure("InvalidUserId", "User Id is required");

            var user = await _userManager.FindByIdAsync(userid);

            if (user is null)
                return Result<IEnumerable<string>>.Failure("UserNotFound", "User was not found");

            var result = await _userManager.GetRolesAsync(user);

            return Result<IEnumerable<string>>.Success(result);
        }

        public async Task<Result<IdentityResult>> AddUserToRoleAsync(string userId, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return Result<IdentityResult>.Failure("InvalidUserId", "User Id is required");

            if (string.IsNullOrWhiteSpace(roleName))
                return Result<IdentityResult>.Failure("InvalidRoleName", "Role Name is required");

            if (!await _roleManager.RoleExistsAsync(roleName))
                return Result<IdentityResult>.Failure("RoleNotFound", "Role does not exist");

            var user = await _userManager.FindByIdAsync(userId);
            if (user is null)
                return Result<IdentityResult>.Failure("UserNotFound", "User was not found");

            if (await _userManager.IsInRoleAsync(user, roleName))
                return Result<IdentityResult>.Failure("UserAlreadyInRole", "User already has this role");

            var identityResult = await _userManager.AddToRoleAsync(user, roleName);

            if (identityResult.Succeeded)
            {
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            return Result<IdentityResult>.Success(identityResult);
        }

        public async Task<Result<IdentityResult>> RemoveUserFromRoleAsync(string userid, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return Result<IdentityResult>.Failure("InvalidUserId", "User Id is required");

            if (string.IsNullOrWhiteSpace(roleName))
                return Result<IdentityResult>.Failure("InvalidRoleName", "Role Name is required");

            if (!await _roleManager.RoleExistsAsync(roleName))
                return Result<IdentityResult>.Failure("RoleNotFound", "Role does not exist");

            var user = await _userManager.FindByIdAsync(userid);

            if (user is null)
                return Result<IdentityResult>.Failure("UserNotFound", "User was not found");

            if (!await _userManager.IsInRoleAsync(user, roleName))
                return Result<IdentityResult>.Failure("UserNotInRole", "User does not have this role");

            var result = await _userManager.RemoveFromRoleAsync(user, roleName);

            if (result.Succeeded)
            {
                user.UpdatedAt = DateTime.UtcNow;
                await _userManager.UpdateAsync(user);
            }

            return Result<IdentityResult>.Success(result);
        }

        public async Task<Result<bool>> IsEmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return Result<bool>.Failure("InvalidEmail", "Email is invalid");

            var user = await _userManager.FindByEmailAsync(email);

            return Result<bool>.Success(user is not null);
        }

        public async Task<Result<bool>> IsUserNameExistsAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return Result<bool>.Failure("InvalidUsername", "Username is invalid");

            var user = await _userManager.FindByNameAsync(username);

            return Result<bool>.Success(user is not null);
        }

        public async Task<Result<bool>> IsInRoleAsync(string userid, string roleName)
        {
            if (string.IsNullOrWhiteSpace(userid))
                return Result<bool>.Failure("InvalidUserId", "User Id is required");

            if (string.IsNullOrWhiteSpace(roleName))
                return Result<bool>.Failure("InvalidRoleName", "Role Name is required");

            if (!await _roleManager.RoleExistsAsync(roleName))
                return Result<bool>.Failure("RoleNotFound", "Role does not exist");

            var user = await _userManager.FindByIdAsync(userid);

            if (user is null)
                return Result<bool>.Failure("UserNotFound", "User was not found");

            var result = await _userManager.IsInRoleAsync(user, roleName);
            return Result<bool>.Success(result);
        }
    }
}