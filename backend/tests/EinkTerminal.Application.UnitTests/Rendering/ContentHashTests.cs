using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class ContentHashTests
{
    [Test]
    public async Task Given_the_same_key_when_hashing_twice_then_the_hash_is_stable()
    {
        var first = ContentHash.Compute("slide:1|{}|800x480");
        var second = ContentHash.Compute("slide:1|{}|800x480");

        await Assert.That(first).IsEqualTo(second);
        await Assert.That(first.Length).IsEqualTo(64);
    }

    [Test]
    public async Task Given_different_keys_when_hashing_then_the_hashes_differ()
    {
        var first = ContentHash.Compute("slide:1|{}|800x480");
        var second = ContentHash.Compute("slide:1|{\"city\":\"ams\"}|800x480");

        await Assert.That(first).IsNotEqualTo(second);
    }
}
