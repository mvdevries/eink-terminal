using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class ViewRenderResolverTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a view without a render when resolving then it renders a png with its own filename")]
    public async Task GivenAViewWithoutARenderWhenResolvingThenItRendersAPngWithItsOwnFilename()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full("weather"));

        var result = await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Filename).StartsWith("weather-");
        await Assert.That(result.Value.ViewId).IsEqualTo(standalone.View.ViewId);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Client.Calls[0].Url.ToString()).EndsWith($"internal/render/views/{standalone.View.ViewId.Value}");
    }

    [Test]
    [DisplayName("given a view that was rendered before when resolving then it reuses the png")]
    public async Task GivenAViewThatWasRenderedBeforeWhenResolvingThenItReusesThePng()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());

        var first = await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(second.Value.Id).IsEqualTo(first.Value.Id);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given two views when resolving both then each gets its own filename")]
    public async Task GivenTwoViewsWhenResolvingBothThenEachGetsItsOwnFilename()
    {
        var context = new Context();
        var weather = context.AddView(StandaloneViews.Full("weather"));
        var agenda = context.AddView(StandaloneViews.Full("agenda"));

        var first = await context.Resolver.ResolveAsync(weather.View.ViewId, CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(agenda.View.ViewId, CancellationToken.None);

        await Assert.That(second.Value.Filename).IsNotEqualTo(first.Value.Filename);
    }

    [Test]
    [DisplayName("given a view when resolving then it reads the cached app data without refreshing")]
    public async Task GivenAViewWhenResolvingThenItReadsTheCachedAppDataWithoutRefreshing()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());

        await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(context.Source.Calls.Single().RefreshData).IsFalse();
    }

    [Test]
    [DisplayName("given an unknown view when resolving then it fails with view not found")]
    public async Task GivenAnUnknownViewWhenResolvingThenItFailsWithViewNotFound()
    {
        var context = new Context();

        var result = await context.Resolver.ResolveAsync(ViewId.New(), CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("render.view_not_found");
        await Assert.That(context.Client.Calls.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a failing worker when resolving then it fails with view unavailable")]
    public async Task GivenAFailingWorkerWhenResolvingThenItFailsWithViewUnavailable()
    {
        var source = new StubStandaloneViewSource();
        var standalone = StandaloneViews.Full();
        source.Add(standalone);
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        var pipeline = new RenderPipeline(repository, new ThrowingRenderClient(), images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
        var resolver = new ViewRenderResolver(source, repository, pipeline, images, new FakeInternalViewUrlBuilder());

        var result = await resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("render.view_unavailable");
    }

    private sealed class Context
    {
        public StubStandaloneViewSource Source { get; } = new();

        public InMemoryRenderRepository Repository { get; } = new();

        public FakeRenderClient Client { get; } = new();

        public InMemoryImageStore Images { get; } = new();

        public ViewRenderResolver Resolver { get; }

        public Context()
        {
            var pipeline = new RenderPipeline(Repository, Client, Images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
            Resolver = new ViewRenderResolver(Source, Repository, pipeline, Images, new FakeInternalViewUrlBuilder());
        }

        public StandaloneView AddView(StandaloneView view)
        {
            Source.Add(view);
            return view;
        }
    }
}
