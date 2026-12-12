using EinkTerminal.Application.Features.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class PlannerService(
    IServiceScopeFactory scopeFactory,
    IOptions<RenderBackgroundOptions> options,
    ILogger<PlannerService> logger) : PeriodicBackgroundService(scopeFactory, logger)
{
    protected override TimeSpan Interval { get; } =
        TimeSpan.FromSeconds(Math.Max(1, options.Value.PlannerIntervalSeconds));

    protected override Task RunAsync(IServiceProvider services, CancellationToken cancellationToken) =>
        services.GetRequiredService<RenderPlanner>().RunOnceAsync(cancellationToken);
}
