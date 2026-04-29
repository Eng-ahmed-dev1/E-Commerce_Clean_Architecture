namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class WishlistController : ControllerBase
    {
        private readonly IWishlistService _wishlistService;
        public WishlistController(IWishlistService wishlistService)
        {
            _wishlistService = wishlistService;
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _wishlistService.GetUserWishlistAsync(userId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPost("{userId:int}/products/{productId:int}")]
        public async Task<IActionResult> Add(int userId, int productId)
        {
            var result = await _wishlistService.AddToWishlistAsync(userId, productId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpDelete("{wishlistId:int}")]
        public async Task<IActionResult> Remove(int wishlistId)
        {
            var result = await _wishlistService.RemoveFromWishlistAsync(wishlistId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }
    }
}
