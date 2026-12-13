using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.QuickCycles;

public static class QuickCycleFeatures
{
    public static IServiceCollection AddQuickCycleFeatures(this IServiceCollection services) => services
        .AddScoped<ManageQuickCycle>()
        .AddScoped<QuickCycleDisplay>();
}
