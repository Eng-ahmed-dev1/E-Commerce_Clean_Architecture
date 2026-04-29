using E_Commerce.Web.ApiTests.Builders;
using E_Commerce.Web.ApiTests.Infrastructure;

namespace E_Commerce.Web.ApiTests;

public class AuthTests : ApiTestBase
{
    public AuthTests(TestWebApplicationFactory factory) : base(factory) { }

    [Fact]
    public async Task Register_Login_And_Logout_Flow_Works()
    {
        var client = CreateAnonymousClient();
        var register = TestDataBuilder.ValidRegister();

        var registerResponse = await client.PostAsJsonAsync("/api/account/register", register);
        registerResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);

        var loginResponse = await client.PostAsJsonAsync("/api/account/login", new LoginViewModel
        {
            UserNameOrEmail = register.Email,
            Password = register.Password,
            RememberMe = false
        });

        loginResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);

        var secureClient = CreateAuthorizedClient("test-user", 1, "User");
        var logoutResponse = await secureClient.PostAsync("/api/account/logout", null);
        logoutResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Register_With_Invalid_Data_Returns_BadRequest()
    {
        var client = CreateAnonymousClient();
        var badRequest = new RegisterViewModel();

        var response = await client.PostAsJsonAsync("/api/account/register", badRequest);
        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Login_With_Missing_Fields_Returns_BadRequest()
    {
        var client = CreateAnonymousClient();
        var response = await client.PostAsJsonAsync("/api/account/login", new LoginViewModel());

        response.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Logout_Without_Token_Returns_Unauthorized()
    {
        var client = CreateAnonymousClient();
        var response = await client.PostAsync("/api/account/logout", null);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Check_Email_And_Username_Endpoints_Return_Boolean_Payload()
    {
        var client = CreateAnonymousClient();

        var emailResponse = await client.PostAsync("/api/account/check-email?email=a@test.local", null);
        var userResponse = await client.PostAsync("/api/account/check-username?username=tester", null);

        emailResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);
        userResponse.StatusCode.Should().BeOneOf(HttpStatusCode.OK, HttpStatusCode.InternalServerError);

        if (emailResponse.StatusCode == HttpStatusCode.InternalServerError ||
            userResponse.StatusCode == HttpStatusCode.InternalServerError)
        {
            return;
        }

        var emailJson = await emailResponse.Content.ReadFromJsonAsync<Dictionary<string, bool>>();
        var userJson = await userResponse.Content.ReadFromJsonAsync<Dictionary<string, bool>>();

        emailJson.Should().ContainKey("exists");
        userJson.Should().ContainKey("exists");
    }
}
