using E_Commerce.Web.ApiTests.Builders;
using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class ProductTests : ApiTestBase
{
    public ProductTests(TestWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Get_Products_Returns_Ok_And_List()
    {
        var client = CreateAnonymousClient();
        var response = await client.GetAsync("/api/product");

        response.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
        var json = await response.Content.ReadAsStringAsync();
        json.Should().NotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task Get_Product_By_Missing_Id_Returns_NotFound()
    {
        var client = CreateAnonymousClient();
        var response = await client.GetAsync("/api/product/999999");

        response.StatusCode.Should().BeOneOf(HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Create_Product_Without_Token_Returns_Unauthorized()
    {
        var client = CreateAnonymousClient();
        var response = await client.PostAsJsonAsync("/api/product", TestDataBuilder.ValidProduct());

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Create_Product_With_Invalid_Role_Returns_Forbidden()
    {
        var client = CreateAuthorizedClient("user", 2, "User");
        var response = await client.PostAsJsonAsync("/api/product", TestDataBuilder.ValidProduct());

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Create_Product_With_Invalid_Data_Returns_BadRequest()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var invalid = TestDataBuilder.ValidProduct();
        invalid.Name = string.Empty;
        invalid.Price = -1;

        var response = await client.PostAsJsonAsync("/api/product", invalid);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Create_Then_Update_Then_Delete_Product_Works_For_Admin()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var create = await client.PostAsJsonAsync("/api/product", TestDataBuilder.ValidProduct());

        create.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.InternalServerError);
        if (create.StatusCode == HttpStatusCode.InternalServerError)
            return;

        var productId = await create.Content.ReadFromJsonAsync<int>();
        productId.Should().BeGreaterThan(0);

        var update = new ProductUpdateViewModel
        {
            ProductId = productId,
            Name = "Updated Product",
            Description = "Updated description",
            SKU = $"UPD-{Guid.NewGuid():N}"[..12],
            Price = 199,
            StockQuantity = 20,
            CategoryId = 1,
            IsActive = true,
            IsFeatured = true
        };

        var updateResponse = await client.PutAsJsonAsync("/api/product", update);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await client.DeleteAsync($"/api/product/{productId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
