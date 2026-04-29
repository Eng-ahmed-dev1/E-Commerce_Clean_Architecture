namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;
        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet("{userId:int}")]
        public async Task<IActionResult> GetByUserId(int userId)
        {
            var result = await _cartService.GetCartByUserIdAsync(userId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPost("{userId:int}/items")]
        public async Task<IActionResult> AddItem(int userId, [FromBody] CartItemCreateViewModel model)
        {
            var result = await _cartService.AddToCartAsync(model, userId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPut("{userId:int}/items")]
        public async Task<IActionResult> UpdateItemQuantity(int userId, [FromBody] CartItemUpdateViewModel model)
        {
            var result = await _cartService.UpdateQuantityAsync(model, userId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpDelete("{userId:int}/items/{cartItemId:int}")]
        public async Task<IActionResult> RemoveItem(int userId, int cartItemId)
        {
            var result = await _cartService.RemoveItemAsync(cartItemId, userId);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }
    }
}
