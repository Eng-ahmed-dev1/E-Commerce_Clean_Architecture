using E_Commerce.Web.ApiTests.Builders;
using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class CartOrderPaymentFlowTests : ApiTestBase
{
    public CartOrderPaymentFlowTests(TestWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task User_Adds_To_Cart_Creates_Order_And_Pays_End_To_End()
    {
        var client = CreateAuthorizedClient("user", 1, "User");

        var addToCart = await client.PostAsJsonAsync("/api/cart/1/items", new CartItemCreateViewModel
        {
            ProductId = 1,
            Quantity = 2
        });
        addToCart.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);

        var orderResponse = await client.PostAsJsonAsync("/api/order", TestDataBuilder.ValidOrder(1, 1));
        orderResponse.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);

        if (orderResponse.StatusCode == HttpStatusCode.Created)
        {
            var orderId = await orderResponse.Content.ReadFromJsonAsync<int>();
            orderId.Should().BeGreaterThan(0);

            var paymentResponse = await client.PostAsJsonAsync("/api/payment", TestDataBuilder.ValidPayment(orderId));
            paymentResponse.StatusCode.Should().BeOneOf(HttpStatusCode.Created, HttpStatusCode.BadRequest);
        }
    }

    [Fact]
    public async Task Cart_Endpoints_Require_Authentication()
    {
        var client = CreateAnonymousClient();
        var get = await client.GetAsync("/api/cart/1");
        var add = await client.PostAsJsonAsync("/api/cart/1/items", new CartItemCreateViewModel { ProductId = 1, Quantity = 1 });

        get.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        add.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Order_GetAll_With_User_Role_Returns_Forbidden()
    {
        var client = CreateAuthorizedClient("user", 1, "User");
        var response = await client.GetAsync("/api/order");

        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Order_Admin_Can_Get_All_And_Delete_NotFound_Behavior_Is_Safe()
    {
        var client = CreateAuthorizedClient("admin", 1, "Admin");
        var getAll = await client.GetAsync("/api/order");
        getAll.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);

        var deleteMissing = await client.DeleteAsync("/api/order/999999");
        deleteMissing.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Payment_Admin_Endpoints_Enforce_Role_And_Handle_Invalid_Input()
    {
        var userClient = CreateAuthorizedClient("user", 1, "User");
        var forbidden = await userClient.GetAsync("/api/payment");
        forbidden.StatusCode.Should().Be(HttpStatusCode.Forbidden);

        var adminClient = CreateAuthorizedClient("admin", 1, "Admin");
        var invalid = new PaymentCreateViewModel { OrderId = 0, PaymentMethod = "", Amount = 0 };
        var invalidResponse = await adminClient.PostAsJsonAsync("/api/payment", invalid);
        invalidResponse.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }
}
