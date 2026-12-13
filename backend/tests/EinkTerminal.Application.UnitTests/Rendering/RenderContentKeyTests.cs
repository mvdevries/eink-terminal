using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderContentKeyTests
{
    [Test]
    public async Task Given_the_same_view_settings_and_size_when_building_then_the_keys_match()
    {
        var viewId = ViewId.New();

        var first = RenderContentKey.For(viewId, "abc", 800, 480);
        var second = RenderContentKey.For(viewId, "abc", 800, 480);

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    public async Task Given_a_different_settings_hash_when_building_then_the_keys_differ()
    {
        var viewId = ViewId.New();

        var first = RenderContentKey.For(viewId, "abc", 800, 480);
        var second = RenderContentKey.For(viewId, "def", 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task Given_a_different_view_when_building_then_the_keys_differ()
    {
        var first = RenderContentKey.For(ViewId.New(), "abc", 800, 480);
        var second = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task Given_a_key_when_building_then_it_carries_the_template_size()
    {
        var key = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(key.Contains("800x480", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task Given_the_same_composite_parts_when_building_then_the_keys_match()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([left, right], 800, 480);

        await Assert.That(first).IsEqualTo(second);
    }

    [Test]
    public async Task Given_a_different_half_settings_hash_when_building_a_composite_then_the_keys_differ()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);
        var changedRight = right with { SettingsHash = "xyz" };

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([left, changedRight], 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task Given_swapped_half_order_when_building_a_composite_then_the_keys_differ()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var first = RenderContentKey.ForComposite([left, right], 800, 480);
        var second = RenderContentKey.ForComposite([right, left], 800, 480);

        await Assert.That(first).IsNotEqualTo(second);
    }

    [Test]
    public async Task Given_a_composite_key_when_building_then_it_carries_the_composite_size()
    {
        var left = new RenderContentPart(ViewId.New(), "abc", 400, 480);
        var right = new RenderContentPart(ViewId.New(), "def", 400, 480);

        var key = RenderContentKey.ForComposite([left, right], 800, 480);

        await Assert.That(key.Contains("800x480", StringComparison.Ordinal)).IsTrue();
        await Assert.That(key.Contains("400x480", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    public async Task given_a_view_when_building_its_key_then_the_image_encoding_version_is_part_of_it()
    {
        var key = RenderContentKey.For(ViewId.New(), "abc", 800, 480);

        await Assert.That(key.EndsWith($"|e{RenderEncoding.Version}", StringComparison.Ordinal)).IsTrue();
    }
}
