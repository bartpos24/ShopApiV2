using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using ShopApi.Domain.Inventories;
using ShopApi.Domain.Products;
using ShopApi.Infrastructure.Persistence;

namespace ShopApi.Infrastructure.Tests;

/// <summary>
/// Sprawdza mapowanie słowników na tabele bez łączenia z bazą (model EF budowany lokalnie).
/// </summary>
public sealed class LookupTablesModelTests
{
    public static TheoryData<Type, string, int, string[]> Lookups => new()
    {
        { typeof(Unit), "Units", 50, ["szt", "kg"] },
        { typeof(InventoryStatus), "InventoryStatuses", 50, ["ACT", "FIN", "BRK"] },
        { typeof(InventoryType), "InventoryTypes", 50, ["FULL", "PART"] },
        { typeof(InventoryExecutionMethod), "InventoryExecutionMethods", 100, ["STOCK"] },
    };

    [Theory]
    [MemberData(nameof(Lookups))]
    public void Lookup_IsMappedToExpectedTable(Type entityClr, string tableName, int nameMaxLength, string[] seededCodes)
    {
        // Arrange
        var entity = BuildModel().FindEntityType(entityClr)!;
        var code = entity.FindProperty("Code")!;
        var name = entity.FindProperty("Name")!;

        // Act & Assert
        Assert.Equal(tableName, entity.GetTableName());
        Assert.Equal(10, code.GetMaxLength());
        Assert.False(code.IsUnicode());
        Assert.False(code.IsNullable);
        Assert.Equal(nameMaxLength, name.GetMaxLength());
        Assert.False(name.IsNullable);
        Assert.Contains(entity.GetIndexes(), index => index.IsUnique && index.Properties.Single().Name == "Code");
        Assert.Equal(seededCodes, entity.GetSeedData().Select(row => (string)row["Code"]!));
    }

    private static IModel BuildModel()
    {
        var options = new DbContextOptionsBuilder<ShopDbContext>()
            .UseSqlServer("Server=localhost,1;Database=ModelOnly;Integrated Security=True")
            .Options;

        using var context = new ShopDbContext(options);

        // Model projektowy zawiera też dane startowe (HasData), których nie ma w modelu uruchomieniowym.
        return context.GetService<IDesignTimeModel>().Model;
    }
}
