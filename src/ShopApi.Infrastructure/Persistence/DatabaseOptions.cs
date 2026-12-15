namespace ShopApi.Infrastructure.Persistence;

/// <summary>
/// Ustawienia połączenia z bazą. Wartość pochodzi z ConnectionStrings:ShopDatabase
/// (lokalnie User Secrets, na serwerze zmienna środowiskowa), nigdy z pliku w repozytorium.
/// </summary>
public sealed class DatabaseOptions
{
    public string ConnectionString { get; set; } = string.Empty;
}
