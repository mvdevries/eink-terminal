using EinkTerminal.Application.Features.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class RetentionService(
    IServiceScopeFactory scopeFactory,
    IOptions<RenderBackgroundOptions> options,
    ILogger<RetentionService> logger) : PeriodicBackgroundService(scopeFactory, logger)
{
    protected override TimeSpan Interval { get; } =
        TimeSpan.FromMinutes(Math.Max(1, options.Value.RetentionIntervalMinutes));

    protected override Task RunAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<RetentionCleaner>().CleanAsync(cancellationToken);
}
