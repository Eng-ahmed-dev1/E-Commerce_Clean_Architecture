namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CouponController : ControllerBase
    {
        private readonly ICouponService _couponService;
        public CouponController(ICouponService couponService)
        {
            _couponService = couponService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _couponService.GetAllAsync();
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _couponService.GetByIdAsync(id);
            return result.IsSuccess ? Ok(result.Data) : NotFound(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CouponCreateViewModel model)
        {
            var result = await _couponService.CreateAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] CouponUpdateViewModel model)
        {
            var result = await _couponService.UpdateAsync(model);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _couponService.DeleteAsync(id);
            return result.IsSuccess ? Ok(result.Data) : BadRequest(result);
        }
    }
}
