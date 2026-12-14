using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Testing;
using Microsoft.Extensions.Logging.Abstractions;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RetentionCleanerTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given expired events when cleaning then it removes them and orphan images")]
    public async Task GivenExpiredEventsWhenCleaningThenItRemovesThemAndOrphanImages()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        await images.SaveAsync("shared.png", new byte[] { 1 }, CancellationToken.None);
        await images.SaveAsync("orphan.png", new byte[] { 2 }, CancellationToken.None);

        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "shared.png", "h1", "shared", 1, Now.AddDays(-1)), CancellationToken.None);
        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "shared.png", "h1", "shared", 1, Now.AddDays(1)), CancellationToken.None);
        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "orphan.png", "h2", "orphan", 1, Now.AddDays(-1)), CancellationToken.None);

        var cleaner = new RetentionCleaner(repository, images, new FixedTimeProvider(Now), NullLogger<RetentionCleaner>.Instance);
        await cleaner.CleanAsync(CancellationToken.None);

        await Assert.That(repository.Stored.Count).IsEqualTo(1);
        await Assert.That(images.Images.ContainsKey("shared.png")).IsTrue();
        await Assert.That(images.Images.ContainsKey("orphan.png")).IsFalse();
    }

    [Test]
    [DisplayName("given no expired events when cleaning then nothing is removed")]
    public async Task GivenNoExpiredEventsWhenCleaningThenNothingIsRemoved()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "live.png", "h", "live", 1, Now.AddDays(5)), CancellationToken.None);

        var cleaner = new RetentionCleaner(repository, images, new FixedTimeProvider(Now), NullLogger<RetentionCleaner>.Instance);
        await cleaner.CleanAsync(CancellationToken.None);

        await Assert.That(repository.Stored.Count).IsEqualTo(1);
    }
}
