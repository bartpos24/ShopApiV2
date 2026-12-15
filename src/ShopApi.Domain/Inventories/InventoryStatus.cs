namespace ShopApi.Domain.Inventories;

/// <summary>Status inwentaryzacji, np. aktywna, zakończona, przerwana.</summary>
public sealed class InventoryStatus
{
    public int Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
