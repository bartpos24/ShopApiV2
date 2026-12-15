namespace ShopApi.Domain.Inventories;

/// <summary>Sposób wykonania inwentaryzacji, np. spis z natury.</summary>
public sealed class InventoryExecutionMethod
{
    public int Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
