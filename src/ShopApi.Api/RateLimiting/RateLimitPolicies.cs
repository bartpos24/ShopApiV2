namespace ShopApi.Api.RateLimiting;

public static class RateLimitPolicies
{
    /// <summary>Zaostrzony limit dla logowania i rejestracji. Użycie: <c>.RequireRateLimiting(RateLimitPolicies.Auth)</c>.</summary>
    public const string Auth = "auth";
}
