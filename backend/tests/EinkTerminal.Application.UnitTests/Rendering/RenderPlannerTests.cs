using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderPlannerTests
{
    [Test]
    [DisplayName("given a plan with current and next when running then each target is rendered")]
    public async Task GivenAPlanWithCurrentAndNextWhenRunningThenEachTargetIsRendered()
    {
        var current = Targets.Slide("current");
        var next = Targets.Slide("next");
        var plan = new StubRenderPlan([current, next]);
        var pipeline = new RecordingRenderPipeline();
        var planner = new RenderPlanner(plan, pipeline, new CountingStateScreenPreRenderer(), NullLogger<RenderPlanner>.Instance);

        await planner.RunOnceAsync(CancellationToken.None);

        await Assert.That(pipeline.Targets.Count).IsEqualTo(2);
        await Assert.That(pipeline.Targets[0]).IsEqualTo(current);
        await Assert.That(pipeline.Targets[1]).IsEqualTo(next);
    }

    [Test]
    [DisplayName("given an empty plan when running then nothing is rendered")]
    public async Task GivenAnEmptyPlanWhenRunningThenNothingIsRendered()
    {
        var plan = new StubRenderPlan([]);
        var pipeline = new RecordingRenderPipeline();
        var planner = new RenderPlanner(plan, pipeline, new CountingStateScreenPreRenderer(), NullLogger<RenderPlanner>.Instance);

        await planner.RunOnceAsync(CancellationToken.None);

        await Assert.That(pipeline.Targets.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a planner run when running then the state screens are rendered once")]
    public async Task GivenAPlannerRunWhenRunningThenTheStateScreensAreRenderedOnce()
    {
        var stateScreens = new CountingStateScreenPreRenderer();
        var planner = new RenderPlanner(new StubRenderPlan([]), new RecordingRenderPipeline(), stateScreens, NullLogger<RenderPlanner>.Instance);

        await planner.RunOnceAsync(CancellationToken.None);

        await Assert.That(stateScreens.Runs).IsEqualTo(1);
    }

    private sealed class CountingStateScreenPreRenderer : IStateScreenPreRenderer
    {
        public int Runs { get; private set; }

        public Task RenderForClaimedDevicesAsync(CancellationToken cancellationToken)
        {
            Runs++;
            return Task.CompletedTask;
        }
    }
}
