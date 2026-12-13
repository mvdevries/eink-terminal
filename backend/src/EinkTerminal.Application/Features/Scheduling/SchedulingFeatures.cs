using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Application.Features.Scheduling;

public static class SchedulingFeatures
{
    public static IServiceCollection AddSchedulingFeatures(this IServiceCollection services) => services
        .AddScoped<SchedulesHandler>()
        .AddScoped<DayPlansHandler>()
        .AddScoped<BlocksHandler>()
        .AddScoped<SlidesHandler>()
        .AddScoped<SlideSkipResolver>()
        .AddScoped<ScheduleResolver>();
}
