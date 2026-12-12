using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Testing;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderCatalogTests
{
    [Test]
    public async Task Given_a_render_with_an_image_when_fetching_the_image_then_it_returns_the_bytes_and_filename()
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
    public async Task Given_a_missing_render_when_fetching_the_image_then_it_returns_null()
    {
        var catalog = new RenderCatalog(new InMemoryRenderRepository(), new InMemoryImageStore());

        var image = await catalog.GetImageAsync(RenderId.New(), CancellationToken.None);

        await Assert.That(image).IsNull();
    }

    [Test]
    public async Task Given_stored_renders_when_listing_then_it_returns_them()
    {
        var repository = new InMemoryRenderRepository();
        await repository.AddAsync(Render.Succeeded(null, null, 800, 480, "a.png", "h", "a", 1, DateTimeOffset.UnixEpoch), CancellationToken.None);

        var catalog = new RenderCatalog(repository, new InMemoryImageStore());
        var page = await catalog.ListAsync(new RenderQuery(null, null, 50), CancellationToken.None);

        await Assert.That(page.Items.Count).IsEqualTo(1);
        await Assert.That(page.NextCursor).IsNull();
    }
}
