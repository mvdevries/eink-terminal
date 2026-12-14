using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using Microsoft.Extensions.DependencyInjection;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

[ClassDataSource<QuickCycleApi>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(QuickCyclePlanTests))]
public sealed class QuickCyclePlanTests(QuickCycleApi api)
{
    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => api.ResetAsync();

    [Test]
    [DisplayName("given enabled cycles of claimed devices when planning then each cycle view is planned once")]
    public async Task GivenEnabledCyclesOfClaimedDevicesWhenPlanningThenEachCycleViewIsPlannedOnce()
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

    [Test]
    [DisplayName("given a disabled cycle and a pending device when planning then their views are not planned")]
    public async Task GivenADisabledCycleAndAPendingDeviceWhenPlanningThenTheirViewsAreNotPlanned()
    {
        var apps = await api.AddAppsAsync(3);
        await api.AddDeviceAsync(claimed: true, cycleEnabled: false, [apps[0]]);
        await api.AddDeviceAsync(claimed: false, cycleEnabled: true, [apps[1]]);
        await api.AddDeviceAsync(claimed: true, cycleEnabled: true, [apps[2]]);

        var targets = await PlanAsync(api);

        await Assert.That(targets.Count).IsEqualTo(1);
        await Assert.That(targets[0].ViewId).IsEqualTo(apps[2].Views[0].Id);
    }

    [Test]
    [DisplayName("given a cycle view that is already rendered when planning then it is not planned again")]
    public async Task GivenACycleViewThatIsAlreadyRenderedWhenPlanningThenItIsNotPlannedAgain()
    {
        var apps = await api.AddAppsAsync(2);
        await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
        await RenderAsync(api, apps[0].Views[0].Id);

        var targets = await PlanAsync(api);

        await Assert.That(targets.Count).IsEqualTo(1);
        await Assert.That(targets[0].ViewId).IsEqualTo(apps[1].Views[0].Id);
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
