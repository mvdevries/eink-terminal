using System.Text.Json;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Features.Scheduling;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Infrastructure.Rendering;

public sealed class RenderPlan(
    DatabaseContext context,
    ScheduleResolver scheduleResolver,
    SlideResolver slideResolver,
    IInternalViewUrlBuilder urlBuilder,
    ISlideDataSource dataSource,
    IStandaloneViewSource standaloneViews,
    TimeProvider timeProvider) : IRenderPlan
{
    public async Task<IReadOnlyList<RenderTarget>> GetCurrentAndNextAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow();
        var deviceIds = await context.Devices
            .AsNoTracking()
            .Where(device => device.Pairing.Status == PairingStatus.Claimed)
            .Select(device => device.Id)
            .ToListAsync(cancellationToken);

        var slides = await CollectSlidesAsync(deviceIds, now, cancellationToken);
        var slideTargets = await BuildTargetsAsync(slides, cancellationToken);
        var quickCycleTargets = await BuildQuickCycleTargetsAsync(deviceIds, cancellationToken);
        return [.. slideTargets, .. quickCycleTargets];
    }

    private async Task<IReadOnlyList<RenderTarget>> BuildQuickCycleTargetsAsync(
        IReadOnlyList<DeviceId> deviceIds,
        CancellationToken cancellationToken)
    {
        var targets = new List<RenderTarget>();
        var seen = new HashSet<string>(StringComparer.Ordinal);

        foreach (var viewId in await QuickCycleViewIdsAsync(deviceIds, cancellationToken))
        {
            var standalone = await standaloneViews.ResolveAsync(viewId, refreshData: true, cancellationToken);
            if (standalone is null)
            {
                continue;
            }

            var target = ViewCompositionFactory.ToTarget(standalone.View, urlBuilder.ForView(viewId), standalone.Data);
            if (seen.Add(target.ContentKey) && !await IsRenderedAsync(target, cancellationToken))
            {
                targets.Add(target);
            }
        }

        return targets;
    }

    private async Task<IReadOnlyList<ViewId>> QuickCycleViewIdsAsync(
        IReadOnlyList<DeviceId> deviceIds,
        CancellationToken cancellationToken)
    {
        var cycles = await context.QuickCycles
            .AsNoTracking()
            .Where(cycle => cycle.Enabled && deviceIds.Contains(cycle.DeviceId))
            .ToListAsync(cancellationToken);
        return cycles.SelectMany(cycle => cycle.OrderedViewIds()).Distinct().ToList();
    }

    private Task<bool> IsRenderedAsync(RenderTarget target, CancellationToken cancellationToken)
    {
        var contentHash = ContentHash.Compute(target.ContentKey);
        return context.Renders
            .AsNoTracking()
            .AnyAsync(render => render.Status == RenderStatus.Ok && render.ContentHash == contentHash, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<SlideId, Slide>> CollectSlidesAsync(
        IReadOnlyList<DeviceId> deviceIds,
        DateTimeOffset now,
        CancellationToken cancellationToken)
    {
        var slides = new Dictionary<SlideId, Slide>();
        foreach (var deviceId in deviceIds)
        {
            var current = await scheduleResolver.ResolveForDeviceAsync(deviceId, now, cancellationToken, refreshData: true);
            var nextMoment = now.AddSeconds(current.RefreshRateSeconds);
            var next = await scheduleResolver.ResolveForDeviceAsync(deviceId, nextMoment, cancellationToken, refreshData: true);

            foreach (var slide in SlideSelection.CurrentAndNext(current, next))
            {
                slides.TryAdd(slide.Id, slide);
            }
        }

        return slides;
    }

    private async Task<IReadOnlyList<RenderTarget>> BuildTargetsAsync(
        IReadOnlyDictionary<SlideId, Slide> slides,
        CancellationToken cancellationToken)
    {
        var targets = new List<RenderTarget>();
        var seen = new HashSet<SlideViewId>();

        foreach (var slide in slides.Values)
        {
            var resolved = await slideResolver.ResolveAsync(slide, cancellationToken);
            var slideUrl = urlBuilder.ForSlide(slide.Id);
            var data = await LoadDataAsync(resolved, cancellationToken);

            foreach (var target in SlideCompositionFactory.ToTargets(resolved, slideUrl, data))
            {
                if (target.SlideViewId is { } slideViewId && seen.Add(slideViewId))
                {
                    targets.Add(target);
                }
            }
        }

        return targets;
    }

    private async Task<IReadOnlyList<JsonDocument>> LoadDataAsync(
        ResolvedSlide resolved,
        CancellationToken cancellationToken)
    {
        var data = new List<JsonDocument>(resolved.Placements.Count);
        foreach (var placement in resolved.Placements)
        {
            data.Add(await dataSource.GetDataAsync(placement.AppId, cancellationToken));
        }

        return data;
    }
}
