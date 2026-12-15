using Microsoft.EntityFrameworkCore;
using ShopApi.Domain.Inventories;
using ShopApi.Domain.Products;

namespace ShopApi.Infrastructure.Persistence;

/// <summary>
/// Kontekst EF Core dla bazy ShopV2. Mapowanie każdej tabeli leży w osobnej klasie w katalogu Configurations.
/// </summary>
public sealed class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Unit> Units => Set<Unit>();

    public DbSet<InventoryStatus> InventoryStatuses => Set<InventoryStatus>();

    public DbSet<InventoryType> InventoryTypes => Set<InventoryType>();

    public DbSet<InventoryExecutionMethod> InventoryExecutionMethods => Set<InventoryExecutionMethod>();

    protected override void OnModelCreating(ModelBuilder modelBuilder) =>
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ShopDbContext).Assembly);
}
