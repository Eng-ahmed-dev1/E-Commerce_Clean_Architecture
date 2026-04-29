namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        public AccountController(IAccountService accountService) => _accountService = accountService;

        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            var result = await _accountService.RegisterAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);
            var result = await _accountService.LoginAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _accountService.Logout();
            return Ok(new { message = "Logged out" });
        }

        [HttpPost("check-email")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckEmailExists([FromQuery] string email)
        {
            var result = await _accountService.IsEmailExistsAsync(email);
            return Ok(new { exists = result.Data });
        }

        [HttpPost("check-username")]
        [AllowAnonymous]
        public async Task<IActionResult> CheckUsernameExists([FromQuery] string username)
        {
            var result = await _accountService.IsUserNameExistsAsync(username);
            return Ok(new { exists = result.Data });
        }
    }
}