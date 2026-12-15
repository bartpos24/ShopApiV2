namespace ShopApi.Domain.Inventories;

/// <summary>Rodzaj inwentaryzacji, np. całościowa lub częściowa.</summary>
public sealed class InventoryType
{
    public int Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
