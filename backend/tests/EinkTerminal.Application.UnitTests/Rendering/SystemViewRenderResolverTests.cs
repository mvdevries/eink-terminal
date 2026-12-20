using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SystemViewRenderResolverTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a pending view when resolving then it renders a png and returns its render")]
    public async Task GivenAPendingViewWhenResolvingThenItRendersAPngAndReturnsItsRender()
    {
        var context = new Context();

        var result = await context.Resolver.ResolveAsync(SystemView.Pending(), CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Filename).StartsWith("pending-");
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given the same system view when resolving twice then the second reuses the cached png")]
    public async Task GivenTheSameSystemViewWhenResolvingTwiceThenTheSecondReusesTheCachedPng()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveAsync(SystemView.NothingScheduled(0), CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(SystemView.NothingScheduled(0), CancellationToken.None);

        await Assert.That(second.Value.Id).IsEqualTo(first.Value.Id);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given different app counts when resolving then each renders its own png")]
    public async Task GivenDifferentAppCountsWhenResolvingThenEachRendersItsOwnPng()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveAsync(SystemView.NothingScheduled(0), CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(SystemView.NothingScheduled(2), CancellationToken.None);

        await Assert.That(second.Value.Filename).IsNotEqualTo(first.Value.Filename);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given the same error reason when resolving twice then it is deduplicated")]
    public async Task GivenTheSameErrorReasonWhenResolvingTwiceThenItIsDeduplicated()
    {
        var context = new Context();

        await context.Resolver.ResolveAsync(SystemView.Error("view removed"), CancellationToken.None);
        await context.Resolver.ResolveAsync(SystemView.Error("view removed"), CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given different error reasons when resolving then each renders its own png")]
    public async Task GivenDifferentErrorReasonsWhenResolvingThenEachRendersItsOwnPng()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveAsync(SystemView.Error("view removed"), CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(SystemView.Error("render timed out"), CancellationToken.None);

        await Assert.That(second.Value.Filename).IsNotEqualTo(first.Value.Filename);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given a cached render whose image was removed when resolving then it renders again")]
    public async Task GivenACachedRenderWhoseImageWasRemovedWhenResolvingThenItRendersAgain()
    {
        var context = new Context();

        await context.Resolver.ResolveAsync(SystemView.Pending(), CancellationToken.None);
        foreach (var path in context.Images.Images.Keys.ToList())
        {
            await context.Images.DeleteAsync(path, CancellationToken.None);
        }

        var second = await context.Resolver.ResolveAsync(SystemView.Pending(), CancellationToken.None);

        await Assert.That(second.IsSuccess).IsTrue();
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given a failing worker when resolving then it returns a failure")]
    public async Task GivenAFailingWorkerWhenResolvingThenItReturnsAFailure()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        var pipeline = new RenderPipeline(repository, new ThrowingRenderClient(), images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
        var resolver = new SystemViewRenderResolver(repository, pipeline, images, new FakeInternalViewUrlBuilder(), new FixedDisplayLanguage());

        var result = await resolver.ResolveAsync(SystemView.NothingScheduled(0), CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("render.system_view_unavailable");
    }

    private sealed class Context
    {
        public InMemoryRenderRepository Repository { get; } = new();

        public FakeRenderClient Client { get; } = new();

        public InMemoryImageStore Images { get; } = new();

        public SystemViewRenderResolver Resolver { get; }

        public Context()
        {
            var pipeline = new RenderPipeline(Repository, Client, Images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
            Resolver = new SystemViewRenderResolver(Repository, pipeline, Images, new FakeInternalViewUrlBuilder(), new FixedDisplayLanguage());
        }
    }
}
