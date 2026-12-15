using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace ShopApi.Api.IntegrationTests;

public sealed class RateLimitingTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task RequestsOverLimit_ReturnTooManyRequestsWithProblemDetails()
    {
        // Arrange
        await using var limitedFactory = WithSettings(new Dictionary<string, string?>
        {
            ["RateLimiting:GlobalPermitLimit"] = "2",
        });
        using var client = limitedFactory.CreateClient();

        // Act
        using var first = await client.GetAsync("/health");
        using var second = await client.GetAsync("/health");
        using var third = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.Equal("application/problem+json", third.Content.Headers.ContentType?.MediaType);
        Assert.NotNull(third.Headers.RetryAfter);
    }

    [Fact]
    public void InvalidLimit_PreventsApplicationStart()
    {
        // Arrange
        using var invalidFactory = WithSettings(new Dictionary<string, string?>
        {
            ["RateLimiting:GlobalPermitLimit"] = "0",
        });

        // Act & Assert
        Assert.Throws<OptionsValidationException>(() => invalidFactory.CreateClient());
    }

    private WebApplicationFactory<Program> WithSettings(Dictionary<string, string?> settings) =>
        factory.WithWebHostBuilder(builder =>
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(settings)));
}
