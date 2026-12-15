using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using ShopApi.Api.RateLimiting;
using ShopApi.Api.Security;
using ShopApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services.AddProblemDetails();
builder.Services.AddHsts(options => options.MaxAge = TimeSpan.FromDays(365));
builder.Services.AddApiRateLimiting();
builder.Services.AddInfrastructure();

var app = builder.Build();

app.UseSecurityHeaders();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRateLimiter();

// Liveness: tylko czy proces odpowiada, bez sprawdzania bazy.
app.MapHealthChecks("/health", new HealthCheckOptions { Predicate = _ => false });

// Readiness: sprawdza m.in. połączenie z bazą.
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains(DependencyInjection.ReadyHealthCheckTag),
});

app.Run();

public partial class Program;
