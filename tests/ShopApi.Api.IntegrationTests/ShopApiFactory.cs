using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace ShopApi.Api.IntegrationTests;

/// <summary>
/// Fabryka aplikacji dla testów. Podstawia nieosiągalny serwer SQL, więc testy nigdy nie łączą się
/// z prawdziwą bazą (także lokalnie, gdzie User Secrets zawierają dane dostępowe).
/// </summary>
public sealed class ShopApiFactory : WebApplicationFactory<Program>
{
    public const string UnreachableConnectionString =
        "Server=localhost,1;Database=ShopApiTests;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=1";

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:ShopDatabase"] = UnreachableConnectionString,
            }));
}
