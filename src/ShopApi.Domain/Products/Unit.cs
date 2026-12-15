namespace ShopApi.Domain.Products;

/// <summary>Jednostka miary produktu, np. sztuka lub kilogram.</summary>
public sealed class Unit
{
    public int Id { get; init; }

    public string Code { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
