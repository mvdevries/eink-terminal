using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderContentKeyTests
{
    [Test]
    [DisplayName("given the same view settings and size when building then the keys match")]
    public async Task GivenTheSameViewSettingsAndSizeWhenBuildingThenTheKeysMatch()
    {
        var viewId = ViewId.New();

        var first = RenderContentKey.For(viewId, "abc", 800, 480);
        var second = RenderContentKey.For(viewId, "abc", 800, 480);

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    [DisplayName("given a different settings hash when building then the keys differ")]
    public async Task GivenADifferentSettingsHashWhenBuildingThenTheKeysDiffer()
    {
        var viewId = ViewId.New();

        var first = RenderContentKey.For(viewId, "abc", 800, 480);
        var second = RenderContentKey.For(viewId, "def", 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    [DisplayName("given a different view when building then the keys differ")]
    public async Task GivenADifferentViewWhenBuildingThenTheKeysDiffer()
    {
        var first = RenderContentKey.For(ViewId.New(), "abc", 800, 480);
        var second = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    [DisplayName("given a key when building then it carries the template size")]
    public async Task GivenAKeyWhenBuildingThenItCarriesTheTemplateSize()
    {
        var key = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(key.Contains("800x480", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given the same composite parts when building then the keys match")]
    public async Task GivenTheSameCompositePartsWhenBuildingThenTheKeysMatch()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([left, right], 800, 480);

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    [DisplayName("given a different half settings hash when building a composite then the keys differ")]
    public async Task GivenADifferentHalfSettingsHashWhenBuildingACompositeThenTheKeysDiffer()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);
        var changedRight = right with { SettingsHash = "xyz" };

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([left, changedRight], 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    [DisplayName("given swapped half order when building a composite then the keys differ")]
    public async Task GivenSwappedHalfOrderWhenBuildingACompositeThenTheKeysDiffer()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([right, left], 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    [DisplayName("given a composite key when building then it carries the composite size")]
    public async Task GivenACompositeKeyWhenBuildingThenItCarriesTheCompositeSize()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var key = RenderContentKey.ForComposite([left, right], 800, 480);

        await Assert.That(key.Contains("800x480", StringComparison.Ordinal)).IsTrue();
        await Assert.That(key.Contains("400x480", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a view when building its key then the image encoding version is part of it")]
    public async Task GivenAViewWhenBuildingItsKeyThenTheImageEncodingVersionIsPartOfIt()
    {
        var key = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(key.EndsWith($"|e{RenderEncoding.Version}", StringComparison.Ordinal)).IsTrue();
    }
}
