using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

public sealed class QuickCyclePlanTests
{
    [Test]
    public async Task Given_enabled_cycles_of_claimed_devices_when_planning_then_each_cycle_view_is_planned_once()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(2);
            await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            await api.AddDeviceAsync(claimed: true, cycleEnabled: true, [apps[0]]);

            var targets = await PlanAsync(api);

            await Assert.That(targets.Count).IsEqualTo(2);
            await Assert.That(ViewIdsOf(targets).SetEquals(apps.Select(app => app.Views[0].Id))).IsTrue();
            await Assert.That(targets.All(target => target.SlideViewId is null)).IsTrue();
            await Assert.That(targets.All(target => target.Url.AbsolutePath.StartsWith("/internal/render/views/", StringComparison.Ordinal))).IsTrue();
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_a_disabled_cycle_and_a_pending_device_when_planning_then_their_views_are_not_planned()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(3);
            await api.AddDeviceAsync(claimed: true, cycleEnabled: false, [apps[0]]);
            await api.AddDeviceAsync(claimed: false, cycleEnabled: true, [apps[1]]);
            await api.AddDeviceAsync(claimed: true, cycleEnabled: true, [apps[2]]);

            var targets = await PlanAsync(api);

            await Assert.That(targets.Count).IsEqualTo(1);
            await Assert.That(targets[0].ViewId).IsEqualTo(apps[2].Views[0].Id);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_a_cycle_view_that_is_already_rendered_when_planning_then_it_is_not_planned_again()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(2);
            await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            await RenderAsync(api, apps[0].Views[0].Id);

            var targets = await PlanAsync(api);

            await Assert.That(targets.Count).IsEqualTo(1);
            await Assert.That(targets[0].ViewId).IsEqualTo(apps[1].Views[0].Id);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    private static async Task<IReadOnlyList<RenderTarget>> PlanAsync(QuickCycleApi api)
    {
        await using var scope = api.Services.CreateAsyncScope();
        return await scope.ServiceProvider.GetRequiredService<IRenderPlan>().GetCurrentAndNextAsync(CancellationToken.None);
    }

    private static async Task RenderAsync(QuickCycleApi api, ViewId viewId)
    {
        await using var scope = api.Services.CreateAsyncScope();
        var result = await scope.ServiceProvider.GetRequiredService<ViewRenderResolver>().ResolveAsync(viewId, CancellationToken.None);
        await Assert.That(result.IsSuccess).IsTrue();
    }

    private static HashSet<ViewId> ViewIdsOf(IEnumerable<RenderTarget> targets) =>
        targets.Where(target => target.ViewId is not null).Select(target => target.ViewId!.Value).ToHashSet();
}
