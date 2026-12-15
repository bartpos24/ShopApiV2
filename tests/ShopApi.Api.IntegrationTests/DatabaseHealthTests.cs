using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ShopApi.Api.IntegrationTests;

public sealed class DatabaseHealthTests(ShopApiFactory factory)
    : IClassFixture<ShopApiFactory>
{
    [Fact]
    public async Task Liveness_DoesNotDependOnDatabase()
    {
        // Arrange
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Readiness_WhenDatabaseUnreachable_ReturnsServiceUnavailableWithoutDetails()
    {
        // Arrange
        using var client = factory.CreateClient();

        // Act
        using var response = await client.GetAsync("/health/ready");
        var body = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.ServiceUnavailable, response.StatusCode);
        Assert.Equal("Unhealthy", body);
    }

    [Fact]
    public void MissingConnectionString_PreventsApplicationStart()
    {
        // Arrange
        using var factoryWithoutConnection = factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) =>
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:ShopDatabase"] = string.Empty,
                })));

        // Act & Assert
        Assert.Throws<OptionsValidationException>(() => factoryWithoutConnection.CreateClient());
    }
}
