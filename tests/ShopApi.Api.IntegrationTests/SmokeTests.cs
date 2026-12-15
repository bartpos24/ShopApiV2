using System.Net;

namespace ShopApi.Api.IntegrationTests;

public sealed class SmokeTests(ShopApiFactory factory)
    : IClassFixture<ShopApiFactory>
{
    [Fact]
    public async Task Get_Health_ReturnsHealthy()
    {
        // Arrange
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body);
    }
}
