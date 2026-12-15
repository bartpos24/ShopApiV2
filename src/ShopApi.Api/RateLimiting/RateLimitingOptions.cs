using System.ComponentModel.DataAnnotations;

namespace ShopApi.Api.RateLimiting;

/// <summary>
/// Limity liczby żądań z jednego adresu IP. Wartości domyślne można nadpisać w sekcji "RateLimiting" konfiguracji.
/// Aplikacja nie startuje, jeśli wartości są poza dozwolonym zakresem.
/// </summary>
public sealed class RateLimitingOptions
{
    public const string SectionName = "RateLimiting";

    [Range(1, 100_000)]
    public int GlobalPermitLimit { get; init; } = 100;

    [Range(1, 3_600)]
    public int GlobalWindowSeconds { get; init; } = 60;

    [Range(1, 1_000)]
    public int AuthPermitLimit { get; init; } = 10;

    [Range(1, 3_600)]
    public int AuthWindowSeconds { get; init; } = 60;
}
