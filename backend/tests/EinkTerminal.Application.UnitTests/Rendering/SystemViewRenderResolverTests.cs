using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SystemViewRenderResolverTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task given_a_pending_view_when_resolving_then_it_renders_a_png_and_returns_its_filename()
    {
        var context = new Context();

        var result = await context.Resolver.ResolveFilenameAsync(SystemView.Pending(), CancellationToken.None);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value).StartsWith("pending-");
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_the_same_system_view_when_resolving_twice_then_the_second_reuses_the_cached_png()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveFilenameAsync(SystemView.Idle("Nothing scheduled"), CancellationToken.None);
        var second = await context.Resolver.ResolveFilenameAsync(SystemView.Idle("Nothing scheduled"), CancellationToken.None);

        await Assert.That(second.Value).IsEqualTo(first.Value);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
        await Assert.That(context.Repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_different_idle_messages_when_resolving_then_each_renders_its_own_png()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveFilenameAsync(SystemView.Idle("Nothing scheduled"), CancellationToken.None);
        var second = await context.Resolver.ResolveFilenameAsync(SystemView.Idle("Back soon"), CancellationToken.None);

        await Assert.That(second.Value).IsNotEqualTo(first.Value);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    public async Task given_the_same_error_reason_when_resolving_twice_then_it_is_deduplicated()
    {
        var context = new Context();

        await context.Resolver.ResolveFilenameAsync(SystemView.Error("view removed"), CancellationToken.None);
        await context.Resolver.ResolveFilenameAsync(SystemView.Error("view removed"), CancellationToken.None);

        await Assert.That(context.Client.Calls.Count).IsEqualTo(1);
    }

    [Test]
    public async Task given_different_error_reasons_when_resolving_then_each_renders_its_own_png()
    {
        var context = new Context();

        var first = await context.Resolver.ResolveFilenameAsync(SystemView.Error("view removed"), CancellationToken.None);
        var second = await context.Resolver.ResolveFilenameAsync(SystemView.Error("render timed out"), CancellationToken.None);

        await Assert.That(second.Value).IsNotEqualTo(first.Value);
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    public async Task given_a_cached_render_whose_image_was_removed_when_resolving_then_it_renders_again()
    {
        var context = new Context();

        await context.Resolver.ResolveFilenameAsync(SystemView.Pending(), CancellationToken.None);
        foreach (var path in context.Images.Images.Keys.ToList())
        {
            await context.Images.DeleteAsync(path, CancellationToken.None);
        }

        var second = await context.Resolver.ResolveFilenameAsync(SystemView.Pending(), CancellationToken.None);

        await Assert.That(second.IsSuccess).IsTrue();
        await Assert.That(context.Client.Calls.Count).IsEqualTo(2);
    }

    [Test]
    public async Task given_a_failing_worker_when_resolving_then_it_returns_a_failure()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        var pipeline = new RenderPipeline(repository, new ThrowingRenderClient(), images, new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
        var resolver = new SystemViewRenderResolver(repository, pipeline, images, new FakeInternalViewUrlBuilder());

        var result = await resolver.ResolveFilenameAsync(SystemView.Idle("Nothing scheduled"), CancellationToken.None);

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
            var pipeline = new RenderPipeline(Repository, Client, Images, new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
            Resolver = new SystemViewRenderResolver(Repository, pipeline, Images, new FakeInternalViewUrlBuilder());
        }
    }
}
