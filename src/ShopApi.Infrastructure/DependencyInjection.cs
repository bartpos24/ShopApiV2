using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.Infrastructure;

public static class DependencyInjection
{
    public const string ReadyHealthCheckTag = "ready";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Odczyt jest leniwy (nie w momencie rejestracji), a walidacja zatrzymuje start aplikacji bez połączenia.
        services.AddOptions<DatabaseOptions>()
            .Configure<IConfiguration>((options, configuration) =>
                options.ConnectionString = configuration.GetConnectionString("ShopDatabase") ?? string.Empty)
            .Validate(
                options => !string.IsNullOrWhiteSpace(options.ConnectionString),
                "Brak ustawienia ConnectionStrings:ShopDatabase. Ustaw je w User Secrets (patrz README).")
            .ValidateOnStart();

        services.AddDbContext<ShopDbContext>((serviceProvider, options) =>
            options.UseSqlServer(serviceProvider.GetRequiredService<IOptions<DatabaseOptions>>().Value.ConnectionString));

        services.AddHealthChecks()
            .AddDbContextCheck<ShopDbContext>(tags: [ReadyHealthCheckTag]);

        return services;
    }
}
