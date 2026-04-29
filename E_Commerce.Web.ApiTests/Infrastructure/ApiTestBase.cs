namespace E_Commerce.Web.ApiTests.Infrastructure;

public abstract class ApiTestBase : IClassFixture<TestWebApplicationFactory>
{
    protected readonly TestWebApplicationFactory Factory;

    protected ApiTestBase(TestWebApplicationFactory factory)
    {
        Factory = factory;
    }

    protected HttpClient CreateAnonymousClient() => Factory.CreateClient();

    protected HttpClient CreateAuthorizedClient(string userName, int userId, string role)
    {
        var client = Factory.CreateClient();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", $"{userName}|{userId}|{role}");
        return client;
    }
}
