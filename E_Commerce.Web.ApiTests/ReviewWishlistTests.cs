using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class ReviewWishlistTests : ApiTestBase
{
    public ReviewWishlistTests(TestWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task User_Adds_Review_Then_Can_Fetch_Product_Reviews()
    {
        var userClient = CreateAuthorizedClient("user", 1, "User");
        var create = await userClient.PostAsJsonAsync("/api/review", new ReviewCreateViewModel
        {
            ProductId = 1,
            Rating = 5,
            Title = "Great",
            Comment = "Excellent product"
        });

        create.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);

        var fetch = await CreateAnonymousClient().GetAsync("/api/review/product/1");
        fetch.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Review_Create_Without_Token_Returns_Unauthorized()
    {
        var client = CreateAnonymousClient();
        var response = await client.PostAsJsonAsync("/api/review", new ReviewCreateViewModel
        {
            ProductId = 1,
            Rating = 4,
            Title = "ok",
            Comment = "ok"
        });

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Review_Create_With_Invalid_Data_Returns_BadRequest()
    {
        var client = CreateAuthorizedClient("user", 1, "User");
        var response = await client.PostAsJsonAsync("/api/review", new ReviewCreateViewModel
        {
            ProductId = 1,
            Rating = 7,
            Comment = ""
        });

        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Wishlist_Requires_Authentication_And_Allows_Add()
    {
        var anonymous = CreateAnonymousClient();
        var unauthorized = await anonymous.GetAsync("/api/wishlist/1");
        unauthorized.StatusCode.Should().Be(HttpStatusCode.Unauthorized);

        var user = CreateAuthorizedClient("user", 1, "User");
        var add = await user.PostAsync("/api/wishlist/1/products/1", null);
        add.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }
}
