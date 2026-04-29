namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartItemController : ControllerBase
    {
        private readonly ICartItemService _cartItemService;
        public CartItemController(ICartItemService cartItemService)
        {
            _cartItemService = cartItemService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _cartItemService.GetAllAsync();
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _cartItemService.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result.Data) : NotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CartItemCreateViewModel model)
        {
            var result = await _cartItemService.CreateAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] CartItemUpdateViewModel model)
        {
            var result = await _cartItemService.UpdateAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _cartItemService.DeleteAsync(id);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }
    }
}
