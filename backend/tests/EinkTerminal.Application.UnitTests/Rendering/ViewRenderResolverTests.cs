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
    public async Task given_a_view_without_a_render_when_resolving_then_it_renders_a_png_with_its_own_filename()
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
    public async Task given_a_view_that_was_rendered_before_when_resolving_then_it_reuses_the_png()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());

        var first = await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(second.Value.Id).IsEqualTo(first.Value.Id);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_two_views_when_resolving_both_then_each_gets_its_own_filename()
    {
        var context = new Context();
        var weather = context.AddView(StandaloneViews.Full("weather"));
        var agenda = context.AddView(StandaloneViews.Full("agenda"));

        var first = await context.Resolver.ResolveAsync(weather.View.ViewId, CancellationToken.None);
        var second = await context.Resolver.ResolveAsync(agenda.View.ViewId, CancellationToken.None);

        await Assert.That(second.Value.Filename).IsNotEqualTo(first.Value.Filename);
    }

    [Test]
    public async Task given_a_view_when_resolving_then_it_reads_the_cached_app_data_without_refreshing()
    {
        var context = new Context();
        var standalone = context.AddView(StandaloneViews.Full());

        await context.Resolver.ResolveAsync(standalone.View.ViewId, CancellationToken.None);

        await Assert.That(context.Source.Calls.Single().RefreshData).IsFalse();
    }

    [Test]
    public async Task given_an_unknown_view_when_resolving_then_it_fails_with_view_not_found()
    {
        var context = new Context();

        var result = await context.Resolver.ResolveAsync(ViewId.New(), CancellationToken.None);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("render.view_not_found");
        await Assert.That(context.Client.Calls.Count).IsEqualTo(0);
    }

    [Test]
    public async Task given_a_failing_worker_when_resolving_then_it_fails_with_view_unavailable()
    {
        var source = new StubStandaloneViewSource();
        var standalone = StandaloneViews.Full();
        source.Add(standalone);
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        var pipeline = new RenderPipeline(repository, new ThrowingRenderClient(), images, new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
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
            var pipeline = new RenderPipeline(Repository, Client, Images, new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
            Resolver = new ViewRenderResolver(Source, Repository, pipeline, Images, new FakeInternalViewUrlBuilder());
        }

        public StandaloneView AddView(StandaloneView view)
        {
            Source.Add(view);
            return view;
        }
    }
}
