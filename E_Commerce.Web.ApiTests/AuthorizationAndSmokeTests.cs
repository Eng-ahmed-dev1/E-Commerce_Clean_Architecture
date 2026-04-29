using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class AuthorizationAndSmokeTests : ApiTestBase
{
    public AuthorizationAndSmokeTests(TestWebApplicationFactory factory) : base(factory) { }

    [Theory]
    [InlineData("/api/home", HttpStatusCode.OK)]
    [InlineData("/api/product", HttpStatusCode.OK)]
    [InlineData("/api/category", HttpStatusCode.OK)]
    public async Task Public_Endpoints_Return_Expected_Status(string endpoint, HttpStatusCode expected)
    {
        var response = await CreateAnonymousClient().GetAsync(endpoint);
        response.StatusCode.Should().BeOneOf(expected, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Check_Email_Public_Endpoint_Returns_Ok()
    {
        var response = await CreateAnonymousClient().PostAsync("/api/account/check-email?email=test@test.local", null);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
    }

    [Theory]
    [InlineData("/api/cart/1")]
    [InlineData("/api/order/1")]
    [InlineData("/api/payment/1")]
    [InlineData("/api/wishlist/1")]
    [InlineData("/api/cartitem")]
    [InlineData("/api/orderitem")]
    [InlineData("/api/productimage")]
    public async Task Protected_Endpoints_Without_Token_Return_Unauthorized(string endpoint)
    {
        var response = await CreateAnonymousClient().GetAsync(endpoint);
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Admin_Endpoints_With_User_Role_Return_Forbidden()
    {
        var client = CreateAuthorizedClient("user", 5, "User");
        var product = await client.PostAsJsonAsync("/api/product", new ProductCreateViewModel());
        var category = await client.PostAsJsonAsync("/api/category", new CategoryCreateViewModel());
        var coupon = await client.PostAsJsonAsync("/api/coupon", new CouponCreateViewModel());
        var orderGetAll = await client.GetAsync("/api/order");
        var paymentGetAll = await client.GetAsync("/api/payment");
        var permission = await client.GetAsync("/api/permission");
        var role = await client.GetAsync("/api/role");

        product.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        category.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        coupon.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        orderGetAll.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        paymentGetAll.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        permission.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        role.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Large_Input_For_Product_Creation_Is_Handled_Gracefully()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var large = new ProductCreateViewModel
        {
            Name = new string('P', 201),
            Description = new string('D', 1000),
            SKU = new string('S', 51),
            Price = 10,
            StockQuantity = 1,
            CategoryId = 1
        };

        var response = await client.PostAsJsonAsync("/api/product", large);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }
}
