using EinkTerminal.Application.Features.Rendering;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderFilenameTests
{
    [Test]
    public async Task Given_a_short_slug_when_building_then_it_joins_slug_hash_and_timestamp()
    {
        var filename = RenderFilename.Build("weather", "abcdef1234567890", 1_700_000_000);

        await Assert.That(filename).IsEqualTo("weather-abcdef12-1700000000");
    }

    [Test]
    public async Task Given_any_input_when_building_then_it_stays_within_the_device_limit()
    {
        var filename = RenderFilename.Build("a-very-long-application-slug", "abcdef1234567890", 1_700_000_000);

        await Assert.That(filename.Length <= RenderFilename.MaxLength).IsTrue();
    }

    [Test]
    public async Task Given_an_empty_slug_when_building_then_it_falls_back_to_view()
    {
        var filename = RenderFilename.Build("   ", "abcdef1234567890", 42);

        await Assert.That(filename).IsEqualTo("view-abcdef12-0000000042");
    }
}
