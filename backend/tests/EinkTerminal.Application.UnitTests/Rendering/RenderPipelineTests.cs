using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Ports;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderPipelineTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Given_a_new_target_when_rendering_then_it_calls_the_worker_and_stores_an_ok_render()
    {
        var repository = new InMemoryRenderRepository { RetentionDays = 7 };
        var client = new FakeRenderClient();
        var images = new InMemoryImageStore();
        var pipeline = NewPipeline(repository, client, images);

        var render = await pipeline.RenderAsync(Targets.Slide("key-a"), CancellationToken.None);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Ok);
        await Assert.That(client.Calls.Count).IsEqualTo(1);
        await Assert.That(images.Images.ContainsKey(render.ImagePath!)).IsTrue();
        await Assert.That(render.ExpiresAt).IsEqualTo(Now.AddDays(7));
    }

    [Test]
    public async Task Given_identical_content_when_rendering_twice_then_the_second_render_is_deduplicated()
    {
        var repository = new InMemoryRenderRepository();
        var client = new FakeRenderClient();
        var images = new InMemoryImageStore();
        var pipeline = NewPipeline(repository, client, images);

        var first = await pipeline.RenderAsync(Targets.Slide("key-b"), CancellationToken.None);
        var second = await pipeline.RenderAsync(Targets.Slide("key-b"), CancellationToken.None);

        await Assert.That(client.Calls.Count).IsEqualTo(1);
        await Assert.That(second.Filename).IsEqualTo(first.Filename);
        await Assert.That(second.ImagePath).IsEqualTo(first.ImagePath);
        await Assert.That(repository.Stored.Count).IsEqualTo(2);
    }

    [Test]
    public async Task Given_a_failing_worker_when_rendering_then_it_records_a_failed_render_without_an_image()
    {
        var repository = new InMemoryRenderRepository();
        var client = new ThrowingRenderClient();
        var images = new InMemoryImageStore();
        var pipeline = NewPipeline(repository, client, images);

        var render = await pipeline.RenderAsync(Targets.Slide("key-c"), CancellationToken.None);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Failed);
        await Assert.That(render.ImagePath).IsNull();
        await Assert.That(render.Error).IsNotNull();
        await Assert.That(images.Images.Count).IsEqualTo(0);
    }

    private static RenderPipeline NewPipeline(InMemoryRenderRepository repository, IRenderClient client, InMemoryImageStore images) =>
        new(repository, client, images, new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
}
