using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace ShopApi.Api.RateLimiting;

public static class RateLimitingExtensions
{
    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddOptions<RateLimitingOptions>()
            .BindConfiguration(RateLimitingOptions.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddRateLimiter(static _ => { });
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<RateLimitingOptions>>(static (options, settings) => Configure(options, settings.Value));

        return services;
    }

    private static void Configure(RateLimiterOptions options, RateLimitingOptions settings)
    {
        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

        options.OnRejected = static (context, _) =>
        {
            if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            {
                context.HttpContext.Response.Headers.RetryAfter =
                    Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);
            }

            return ValueTask.CompletedTask;
        };

        // Limit dla wszystkich żądań. Działa przed limitem nazwanym.
        options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(context =>
            FixedWindowPerClient(context, settings.GlobalPermitLimit, settings.GlobalWindowSeconds));

        options.AddPolicy(RateLimitPolicies.Auth, context =>
            FixedWindowPerClient(context, settings.AuthPermitLimit, settings.AuthWindowSeconds));
    }

    // Za reverse proxy RemoteIpAddress to adres proxy. Przed wdrożeniem trzeba skonfigurować ForwardedHeaders.
    private static RateLimitPartition<string> FixedWindowPerClient(HttpContext context, int permitLimit, int windowSeconds)
    {
        var clientKey = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        return RateLimitPartition.GetFixedWindowLimiter(clientKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = TimeSpan.FromSeconds(windowSeconds),
            QueueLimit = 0,
        });
    }
}
