using System.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace ShopApi.Api.IntegrationTests;

public sealed class TransportSecurityTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task HttpRequest_IsRedirectedToHttps()
    {
        // Arrange
        await using var httpsFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            builder.UseSetting("https_port", "443");
        });
        using var client = httpsFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            BaseAddress = new Uri("http://localhost"),
        });

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.Equal(HttpStatusCode.TemporaryRedirect, response.StatusCode);
        Assert.Equal("https://localhost/health", response.Headers.Location?.ToString());
    }

    [Fact]
    public async Task HttpsRequest_InProduction_ContainsHstsHeader()
    {
        // Arrange
        await using var productionFactory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Production");
            // HSTS domyślnie pomija localhost, więc na potrzeby testu czyścimy listę wyłączeń.
            builder.ConfigureServices(services =>
                services.Configure<HstsOptions>(options => options.ExcludedHosts.Clear()));
        });
        using var client = productionFactory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });

        // Act
        using var response = await client.GetAsync("/health");

        // Assert
        Assert.True(response.Headers.TryGetValues("Strict-Transport-Security", out var values));
        Assert.Contains("max-age=31536000", string.Join(';', values), StringComparison.Ordinal);
    }
}
