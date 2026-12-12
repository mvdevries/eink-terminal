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
}
