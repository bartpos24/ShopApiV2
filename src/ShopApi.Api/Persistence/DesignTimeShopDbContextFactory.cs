using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.Api.Persistence;

/// <summary>
/// Używana wyłącznie przez narzędzia <c>dotnet ef</c>. Łączy się kontem migratora (ConnectionStrings:ShopDatabaseMigrator),
/// a nie kontem aplikacji, które nie ma uprawnień do zmiany struktury bazy. Nie uruchamia aplikacji.
/// </summary>
public sealed class DesignTimeShopDbContextFactory : IDesignTimeDbContextFactory<ShopDbContext>
{
    public ShopDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("ShopDatabaseMigrator");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Brak ustawienia ConnectionStrings:ShopDatabaseMigrator (User Secrets lub zmienna środowiskowa ConnectionStrings__ShopDatabaseMigrator).");
        }

        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ShopDbContext(options);
    }
}
