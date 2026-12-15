using Microsoft.EntityFrameworkCore;

namespace ShopApi.Infrastructure.Persistence;

/// <summary>
/// Kontekst EF Core dla bazy ShopV2. Tabele (DbSet) dodamy razem z encjami domeny.
/// </summary>
public sealed class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options);
