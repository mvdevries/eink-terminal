using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class ContentHashTests
{
    [Test]
    [DisplayName("given the same key when hashing twice then the hash is stable")]
    public async Task GivenTheSameKeyWhenHashingTwiceThenTheHashIsStable()
    {
        var first = ContentHash.Compute("slide:1|{}|800x480");
        var second = ContentHash.Compute("slide:1|{}|800x480");

        await Assert.That(first).IsEqualTo(second);
        await Assert.That(first.Length).IsEqualTo(64);
    }

    [Test]
    [DisplayName("given different keys when hashing then the hashes differ")]
    public async Task GivenDifferentKeysWhenHashingThenTheHashesDiffer()
    {
        var first = ContentHash.Compute("slide:1|{}|800x480");
        var second = ContentHash.Compute("slide:1|{\"city\":\"ams\"}|800x480");

        await Assert.That(first).IsNotEqualTo(second);
    }
}
