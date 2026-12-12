using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderPlannerTests
{
    [Test]
    public async Task Given_a_plan_with_current_and_next_when_running_then_each_target_is_rendered()
    {
        var current = Targets.Slide("current");
        var next = Targets.Slide("next");
        var plan = new StubRenderPlan([current, next]);
        var pipeline = new RecordingRenderPipeline();
        var planner = new RenderPlanner(plan, pipeline, NullLogger<RenderPlanner>.Instance);

        await planner.RunOnceAsync(CancellationToken.None);

        await Assert.That(pipeline.Targets.Count).IsEqualTo(2);
        await Assert.That(pipeline.Targets[0]).IsEqualTo(current);
        await Assert.That(pipeline.Targets[1]).IsEqualTo(next);
    }

    [Test]
    public async Task Given_an_empty_plan_when_running_then_nothing_is_rendered()
    {
        var plan = new StubRenderPlan([]);
        var pipeline = new RecordingRenderPipeline();
        var planner = new RenderPlanner(plan, pipeline, NullLogger<RenderPlanner>.Instance);

        await planner.RunOnceAsync(CancellationToken.None);

        await Assert.That(pipeline.Targets.Count).IsEqualTo(0);
    }
}
