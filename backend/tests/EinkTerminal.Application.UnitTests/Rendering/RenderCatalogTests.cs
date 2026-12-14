using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Testing;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderCatalogTests
{
    [Test]
    [DisplayName("given a render with an image when fetching the image then it returns the bytes and filename")]
    public async Task GivenARenderWithAnImageWhenFetchingTheImageThenItReturnsTheBytesAndFilename()
    {
        var repository = new InMemoryRenderRepository();
        var images = new InMemoryImageStore();
        await images.SaveAsync("slide.png", new byte[] { 9, 8, 7 }, CancellationToken.None);
        var render = Render.Succeeded(null, null, 800, 480, "slide.png", "hash", "slide-hash", 5, DateTimeOffset.UnixEpoch);
        await repository.AddAsync(render, CancellationToken.None);

        var catalog = new RenderCatalog(repository, images);
        var image = await catalog.GetImageAsync(render.Id, CancellationToken.None);

        await Assert.That(image).IsNotNull();
        await Assert.That(image!.Filename).IsEqualTo("slide-hash");
        await Assert.That(image.Bytes.Length).IsEqualTo(3);
    }

    [Test]
    [DisplayName("given a missing render when fetching the image then it returns null")]
    public async Task GivenAMissingRenderWhenFetchingTheImageThenItReturnsNull()
    {
        var catalog = new RenderCatalog(new InMemoryRenderRepository(), new InMemoryImageStore());

        var image = await catalog.GetImageAsync(RenderId.New(), CancellationToken.None);

        await Assert.That(image).IsNull();
    }

    [Test]
    [DisplayName("given stored renders when listing then it returns them")]
    public async Task GivenStoredRendersWhenListingThenItReturnsThem()
    {
        var repository = new InMemoryRenderRepository();
        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "a.png", "h", "a", 1, DateTimeOffset.UnixEpoch), CancellationToken.None);

        var catalog = new RenderCatalog(repository, new InMemoryImageStore());
        var page = await catalog.ListAsync(new RenderQuery(null, null, 50), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(1);
        await Assert.That(page.NextCursor).IsNull();
    }

    [Test]
    [DisplayName("given renders of multiple apps when filtering on app then only that app is returned")]
    public async Task GivenRendersOfMultipleAppsWhenFilteringOnAppThenOnlyThatAppIsReturned()
    {
        var (catalog, wanted, other, appId, _) = await CatalogWithTwoApps();

        var page = await catalog.ListAsync(new RenderQuery(null, null, 50, appId), CancellationToken.None);

        await Assert.That(page.Items.Select(render => render.Id).ToList()).IsEquivalentTo(wanted.Select(render => render.Id).ToList());
        await Assert.That(page.Items.Any(render => other.Contains(render))).IsFalse();
    }

    [Test]
    [DisplayName("given renders of multiple apps when filtering on app and status then both filters apply")]
    public async Task GivenRendersOfMultipleAppsWhenFilteringOnAppAndStatusThenBothFiltersApply()
    {
        var (catalog, wanted, _, appId, _) = await CatalogWithTwoApps();

        var page = await catalog.ListAsync(new RenderQuery(RenderStatus.Failed, null, 50, appId), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(1);
        await Assert.That(page.Items[0].Id).IsEqualTo(wanted.Single(render => render.Status == RenderStatus.Failed).Id);
    }

    [Test]
    [DisplayName("given an unknown app when filtering on app then nothing is returned")]
    public async Task GivenAnUnknownAppWhenFilteringOnAppThenNothingIsReturned()
    {
        var (catalog, _, _, _, _) = await CatalogWithTwoApps();

        var page = await catalog.ListAsync(new RenderQuery(null, null, 50, AppId.New()), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given renders of multiple apps when no app filter then all are returned")]
    public async Task GivenRendersOfMultipleAppsWhenNoAppFilterThenAllAreReturned()
    {
        var (catalog, wanted, other, _, _) = await CatalogWithTwoApps();

        var page = await catalog.ListAsync(new RenderQuery(null, null, 50), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(wanted.Count + other.Count);
    }

    [Test]
    [DisplayName("given more app renders than take when filtering on app then the page is limited and has a cursor")]
    public async Task GivenMoreAppRendersThanTakeWhenFilteringOnAppThenThePageIsLimitedAndHasACursor()
    {
        var (catalog, _, _, appId, _) = await CatalogWithTwoApps();

        var page = await catalog.ListAsync(new RenderQuery(null, null, 1, appId), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(1);
        await Assert.That(page.NextCursor).IsNotNull();
    }

    private static async Task<(RenderCatalog Catalog, List<Render> Wanted, List<Render> Other, AppId AppId, AppId OtherAppId)> CatalogWithTwoApps()
    {
        var repository = new InMemoryRenderRepository();
        var appId = AppId.New();
        var otherAppId = AppId.New();
        var viewId = ViewId.New();
        var otherViewId = ViewId.New();
        repository.RegisterAppViews(appId, viewId);
        repository.RegisterAppViews(otherAppId, otherViewId);

        var wanted = new List<Render>
        {
            Render.Succeeded(viewId, null, 800, 480, "a.png", "h1", "a", 1, DateTimeOffset.UnixEpoch.AddMinutes(1)),
            Render.Failed(viewId, null, 800, 480, "boom", 1, DateTimeOffset.UnixEpoch.AddMinutes(2)),
        };
        var other = new List<Render>
        {
            Render.Succeeded(otherViewId, null, 800, 480, "b.png", "h2", "b", 1, DateTimeOffset.UnixEpoch.AddMinutes(3)),
            Render.Succeeded(null, null, 800, 480, "c.png", "h3", "c", 1, DateTimeOffset.UnixEpoch.AddMinutes(4)),
        };
        foreach (var render in wanted.Concat(other))
        {
            await repository.AddAsync(render, CancellationToken.None);
        }

        return (new RenderCatalog(repository, new InMemoryImageStore()), wanted, other, appId, otherAppId);
    }
}
