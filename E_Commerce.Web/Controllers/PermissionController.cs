namespace E_Commerce.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class PermissionController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(Array.Empty<object>());
        }
    }
}
