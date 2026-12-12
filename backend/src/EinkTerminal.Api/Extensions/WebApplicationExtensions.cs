using EinkTerminal.Api.Endpoints;
using EinkTerminal.Application.Extensions;
using EinkTerminal.Infrastructure.Database.Extensions;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Scalar.AspNetCore;

namespace EinkTerminal.Api.Extensions;

public static class WebApplicationExtensions
{
    private const string SpaFallbackPattern = "{*path:regex(^(?!(api|mgmt|internal|health|openapi|scalar)(/|$)).*$)}";

    public static async Task MigrateEinkTerminalDatabaseIfConfiguredAsync(this WebApplication app)
    {
        if (string.IsNullOrWhiteSpace(app.Configuration.GetConnectionString(EinkTerminal.Infrastructure.Database.Extensions.ServiceCollectionExtensions.ConnectionName)))
        {
            return;
        }

        await app.Services.MigrateEinkTerminalDatabaseAsync();
    }

    public static async Task SeedEinkTerminalDefaultsIfConfiguredAsync(this WebApplication app)
    {
        if (string.IsNullOrWhiteSpace(app.Configuration.GetConnectionString(EinkTerminal.Infrastructure.Database.Extensions.ServiceCollectionExtensions.ConnectionName)))
        {
            return;
        }

        await app.Services.SeedEinkTerminalDefaultsAsync();
    }

    public static WebApplication UseEinkTerminalApi(this WebApplication app)
    {
        app.UseForwardedHeaders();

        if (app.Environment.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseExceptionHandler();
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapEinkTerminalEndpoints();

        return app;
    }

    private static WebApplication MapEinkTerminalEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false }).AllowAnonymous();
        app.MapHealthChecks("/health/ready", new HealthCheckOptions { Predicate = check => check.Tags.Contains("ready") }).AllowAnonymous();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi().AllowAnonymous();
            app.MapScalarApiReference("/scalar").AllowAnonymous();
        }

        foreach (var endpoint in app.Services.GetServices<IEndpoint>())
        {
            endpoint.Configure(app);
        }

        app.MapFallbackToFile(SpaFallbackPattern, "index.html").AllowAnonymous();

        return app;
    }
}
