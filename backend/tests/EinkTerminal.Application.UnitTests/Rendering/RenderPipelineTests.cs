using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.Ports;
using EinkTerminal.Application.UnitTests.Support;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderPipelineTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a new target when rendering then it calls the worker and stores an ok render")]
    public async Task GivenANewTargetWhenRenderingThenItCallsTheWorkerAndStoresAnOkRender()
    {
        var repository = new InMemoryRenderRepository { RetentionHours = 7 };
        var client = new FakeRenderClient();
        var images = new InMemoryImageStore();
        var pipeline = NewPipeline(repository, client, images);

        var render = await pipeline.RenderAsync(Targets.Slide("key-a"), CancellationToken.None);

        await Assert.That(render.Status).IsEqualTo(RenderStatus.Ok);
        await Assert.That(client.Calls.Count).IsEqualTo(1);
        await Assert.That(images.Images.ContainsKey(render.ImagePath!)).IsTrue();
        await Assert.That(render.ExpiresAt).IsEqualTo(Now.AddHours(7));
    }

    [Test]
    [DisplayName("given identical content when rendering twice then the existing render is reused without a new row")]
    public async Task GivenIdenticalContentWhenRenderingTwiceThenTheExistingRenderIsReusedWithoutANewRow()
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
        await Assert.That(second.Id).IsEqualTo(first.Id);
        await Assert.That(repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given a placement with an ok render when the planner renders it again then no new row is stored")]
    public async Task GivenAPlacementWithAnOkRenderWhenThePlannerRendersItAgainThenNoNewRowIsStored()
    {
        var repository = new InMemoryRenderRepository();
        var client = new FakeRenderClient();
        var pipeline = NewPipeline(repository, client, new InMemoryImageStore());
        var target = PlacementTarget("key-d", new SlideViewId(Guid.NewGuid()));

        var first = await pipeline.RenderAsync(target, CancellationToken.None);
        await pipeline.RenderAsync(target, CancellationToken.None);
        var third = await pipeline.RenderAsync(target, CancellationToken.None);

        await Assert.That(client.Calls.Count).IsEqualTo(1);
        await Assert.That(third.Id).IsEqualTo(first.Id);
        await Assert.That(repository.Stored.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given a reused render when rendering again then its expiry is extended")]
    public async Task GivenAReusedRenderWhenRenderingAgainThenItsExpiryIsExtended()
    {
        var repository = new InMemoryRenderRepository { RetentionHours = 1 };
        var pipeline = NewPipeline(repository, new FakeRenderClient(), new InMemoryImageStore());
        var target = PlacementTarget("key-e", new SlideViewId(Guid.NewGuid()));
        await pipeline.RenderAsync(target, CancellationToken.None);
        repository.RetentionHours = 3;

        var reused = await pipeline.RenderAsync(target, CancellationToken.None);

        await Assert.That(reused.ExpiresAt).IsEqualTo(Now.AddHours(3));
    }

    [Test]
    [DisplayName("given two placements with identical content when rendering both then each placement gets one row with the same image")]
    public async Task GivenTwoPlacementsWithIdenticalContentWhenRenderingBothThenEachPlacementGetsOneRowWithTheSameImage()
    {
        var repository = new InMemoryRenderRepository();
        var client = new FakeRenderClient();
        var pipeline = NewPipeline(repository, client, new InMemoryImageStore());
        var firstPlacement = new SlideViewId(Guid.NewGuid());
        var secondPlacement = new SlideViewId(Guid.NewGuid());

        var first = await pipeline.RenderAsync(PlacementTarget("key-f", firstPlacement), CancellationToken.None);
        var second = await pipeline.RenderAsync(PlacementTarget("key-f", secondPlacement), CancellationToken.None);
        await pipeline.RenderAsync(PlacementTarget("key-f", secondPlacement), CancellationToken.None);

        await Assert.That(client.Calls.Count).IsEqualTo(1);
        await Assert.That(second.SlideViewId).IsEqualTo(secondPlacement);
        await Assert.That(second.ImagePath).IsEqualTo(first.ImagePath);
        await Assert.That(repository.Stored.Count).IsEqualTo(2);
    }

    [Test]
    [DisplayName("given a placement whose latest render failed when identical content is rendered then a new ok row is stored")]
    public async Task GivenAPlacementWhoseLatestRenderFailedWhenIdenticalContentIsRenderedThenANewOkRowIsStored()
    {
        var repository = new InMemoryRenderRepository();
        var pipeline = NewPipeline(repository, new FakeRenderClient(), new InMemoryImageStore());
        var placement = new SlideViewId(Guid.NewGuid());
        var target = PlacementTarget("key-g", placement);
        await pipeline.RenderAsync(target, CancellationToken.None);
        await repository.AddAsync(Render.Failed(null, placement, 800, 480, "worker unavailable", 0, Now.AddDays(1)), CancellationToken.None);

        var recovered = await pipeline.RenderAsync(target, CancellationToken.None);

        await Assert.That(recovered.Status).IsEqualTo(RenderStatus.Ok);
        await Assert.That(repository.Stored.Count).IsEqualTo(3);
        await Assert.That((await repository.FindLatestForPlacementAsync(placement, CancellationToken.None))!.Id).IsEqualTo(recovered.Id);
    }

    [Test]
    [DisplayName("given a failing worker when rendering then it records a failed render without an image")]
    public async Task GivenAFailingWorkerWhenRenderingThenItRecordsAFailedRenderWithoutAnImage()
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

    [Test]
    [DisplayName("given new content for the same screen when rendering then the filename keeps its screen key and gets a new version")]
    public async Task GivenNewContentForTheSameScreenWhenRenderingThenTheFilenameKeepsItsScreenKeyAndGetsANewVersion()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        var pipeline = NewPipeline(repository, new FakeRenderClient(), images);
        var slideViewId = SlideViewId.New();

        var first = await pipeline.RenderAsync(PlacementTarget("content-1", slideViewId), CancellationToken.None);
        var second = await pipeline.RenderAsync(PlacementTarget("content-2", slideViewId), CancellationToken.None);

        await Assert.That(second.Filename[..RenderFilename.ScreenKeyLength]).IsEqualTo(first.Filename[..RenderFilename.ScreenKeyLength]);
        await Assert.That(second.Filename).IsNotEqualTo(first.Filename);
    }

    private static RenderTarget PlacementTarget(string contentKey, SlideViewId slideViewId) =>
        Targets.Slide(contentKey) with { SlideViewId = slideViewId };

    private static RenderPipeline NewPipeline(InMemoryRenderRepository repository, IRenderClient client, InMemoryImageStore images) =>
        new(repository, client, images, new InMemoryScreenNumbers(), new FixedTimeProvider(Now), NullLogger<RenderPipeline>.Instance);
}
