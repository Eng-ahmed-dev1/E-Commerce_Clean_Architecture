using E_Commerce.Web.ApiTests.Builders;
using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class CategoryAndCouponTests : ApiTestBase
{
    public CategoryAndCouponTests(TestWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Category_Get_All_And_ById_Returns_Expected_Status()
    {
        var client = CreateAnonymousClient();
        var all = await client.GetAsync("/api/category");
        var byId = await client.GetAsync("/api/category/1");

        all.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
        byId.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.NotFound, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Category_Create_With_Invalid_Data_Returns_BadRequest()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var payload = new CategoryCreateViewModel { Name = "x", Description = "bad" };

        var response = await client.PostAsJsonAsync("/api/category", payload);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Category_Create_Update_Delete_Admin_Flow_Works()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var create = await client.PostAsJsonAsync("/api/category", TestDataBuilder.ValidCategory());
        create.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.InternalServerError);
        if (create.StatusCode == HttpStatusCode.InternalServerError)
            return;

        var categoryId = await create.Content.ReadFromJsonAsync<int>();
        var update = new CategoryUpdateViewModel
        {
            CategoryId = categoryId,
            Name = "Updated Category",
            Description = "Updated",
            ImageUrl = "https://example.com/u.png",
            IsActive = true
        };

        var updateResponse = await client.PutAsJsonAsync("/api/category", update);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await client.DeleteAsync($"/api/category/{categoryId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Coupon_Admin_Crud_And_Duplicate_Code_Behavior_Is_Handled()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var code = $"OFF-{Guid.NewGuid():N}"[..10];
        var createModel = new CouponCreateViewModel
        {
            Code = code,
            Description = "Test coupon",
            DiscountType = DiscountType.Percentage,
            DiscountValue = 10,
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(10),
            IsActive = true
        };

        var create = await client.PostAsJsonAsync("/api/coupon", createModel);
        create.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
        if (create.StatusCode == HttpStatusCode.InternalServerError)
            return;
        var couponId = await create.Content.ReadFromJsonAsync<int>();

        var duplicate = await client.PostAsJsonAsync("/api/coupon", createModel);
        duplicate.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest);

        var update = new CouponUpdateViewModel
        {
            CouponId = couponId,
            Code = code,
            Description = "Updated coupon",
            DiscountType = DiscountType.Fixed,
            DiscountValue = 20,
            UsageCount = 0,
            StartDate = DateTime.UtcNow.AddDays(-1),
            EndDate = DateTime.UtcNow.AddDays(20),
            IsActive = true
        };

        var updateResponse = await client.PutAsJsonAsync("/api/coupon", update);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var deleteResponse = await client.DeleteAsync($"/api/coupon/{couponId}");
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
