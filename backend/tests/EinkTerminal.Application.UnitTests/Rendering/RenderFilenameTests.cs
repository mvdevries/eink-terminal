using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderFilenameTests
{

    private const long Timestamp = 1_700_000_000;
    private const int DevicePrefixLength = 13;

    [Test]
    [DisplayName("given a short slug when building then the screen key is exactly thirteen characters starting with the slug")]
    public async Task GivenAShortSlugWhenBuildingThenTheScreenKeyIsExactlyThirteenCharactersStartingWithTheSlug()
    {
        var filename = RenderFilename.Build("weather", 1, 1, Timestamp);

        await Assert.That(filename[..DevicePrefixLength]).StartsWith("weather-");
        await Assert.That(filename[DevicePrefixLength]).IsEqualTo('-');
    }

    [Test]
    [DisplayName("given a long slug when building then the slug is shortened and the screen key is still thirteen characters")]
    public async Task GivenALongSlugWhenBuildingThenTheSlugIsShortenedAndTheScreenKeyIsStillThirteenCharacters()
    {
        var filename = RenderFilename.Build("indoor-temperature", 1, 1, Timestamp);

        await Assert.That(filename[..DevicePrefixLength]).StartsWith("indoor-t-");
        await Assert.That(filename[DevicePrefixLength]).IsEqualTo('-');
    }

    [Test]
    [DisplayName("given two versions of the same screen when building then the first thirteen characters are equal")]
    public async Task GivenTwoVersionsOfTheSameScreenWhenBuildingThenTheFirstThirteenCharactersAreEqual()
    {
        var first = RenderFilename.Build("weather", 1, 1, Timestamp);
        var second = RenderFilename.Build("weather", 1, 2, Timestamp + 600);

        await Assert.That(second[..DevicePrefixLength]).IsEqualTo(first[..DevicePrefixLength]);
        await Assert.That(second).IsNotEqualTo(first);
    }

    [Test]
    [DisplayName("given two screens with the same slug when building then the first thirteen characters differ")]
    public async Task GivenTwoScreensWithTheSameSlugWhenBuildingThenTheFirstThirteenCharactersDiffer()
    {
        var first = RenderFilename.Build("weather", 1, 1, Timestamp);
        var second = RenderFilename.Build("weather", 2, 1, Timestamp);

        await Assert.That(second[..DevicePrefixLength]).IsNotEqualTo(first[..DevicePrefixLength]);
    }

    [Test]
    [DisplayName("given any slug when building then the filename stays within the device limit")]
    [Arguments("weather")]
    [Arguments("indoor-temperature")]
    [Arguments("a-very-long-application-slug")]
    [Arguments("pending")]
    [Arguments("   ")]
    public async Task GivenAnySlugWhenBuildingThenTheFilenameStaysWithinTheDeviceLimit(string slug)
    {
        var filename = RenderFilename.Build(slug, 1, 1, Timestamp);

        await Assert.That(filename.Length <= RenderFilename.MaxLength).IsTrue();
    }

    [Test]
    [DisplayName("given a timestamp when building then it forms the last ten characters")]
    public async Task GivenATimestampWhenBuildingThenItFormsTheLastTenCharacters()
    {
        var filename = RenderFilename.Build("weather", 1, 1, Timestamp);

        await Assert.That(filename[^RenderFilename.TimestampLength..]).IsEqualTo("1700000000");
    }

    [Test]
    [DisplayName("given a small timestamp when building then it is padded to ten digits")]
    public async Task GivenASmallTimestampWhenBuildingThenItIsPaddedToTenDigits()
    {
        var filename = RenderFilename.Build("weather", 1, 1, 42);

        await Assert.That(filename[^RenderFilename.TimestampLength..]).IsEqualTo("0000000042");
    }

    [Test]
    [DisplayName("given a version when building then its code sits between screen key and timestamp")]
    public async Task GivenAVersionWhenBuildingThenItsCodeSitsBetweenScreenKeyAndTimestamp()
    {
        var filename = RenderFilename.Build("weather", 1, 1, Timestamp);

        await Assert.That(filename).IsEqualTo($"{RenderFilename.ScreenKey("weather", 1)}-{ScrambledCode.Encode(1, RenderFilename.VersionLength)}-1700000000");
    }

    [Test]
    [DisplayName("given many versions of one screen when building then every filename is different")]
    public async Task GivenManyVersionsOfOneScreenWhenBuildingThenEveryFilenameIsDifferent()
    {
        var filenames = Enumerable.Range(1, 5000).Select(version => RenderFilename.Build("weather", 1, version, Timestamp)).ToHashSet();

        await Assert.That(filenames.Count).IsEqualTo(5000);
    }

    [Test]
    [DisplayName("given an empty slug when building then the screen key falls back to view")]
    public async Task GivenAnEmptySlugWhenBuildingThenTheScreenKeyFallsBackToView()
    {
        var filename = RenderFilename.Build("   ", 1, 1, Timestamp);

        await Assert.That(filename).StartsWith("view-");
    }

    [Test]
    [DisplayName("given a slug with unsafe characters when building then only lowercase letters digits and dashes remain")]
    public async Task GivenASlugWithUnsafeCharactersWhenBuildingThenOnlyLowercaseLettersDigitsAndDashesRemain()
    {
        var filename = RenderFilename.Build("Weer & Wind!", 1, 1, Timestamp);

        await Assert.That(filename.All(character => char.IsAsciiLetterLower(character) || char.IsAsciiDigit(character) || character == '-')).IsTrue();
    }

    [Test]
    [DisplayName("given a system screen when building two versions then the screen key stays the same")]
    [Arguments("pending")]
    [Arguments("sleeping")]
    [Arguments("empty")]
    [Arguments("error")]
    public async Task GivenASystemScreenWhenBuildingTwoVersionsThenTheScreenKeyStaysTheSame(string slug)
    {
        var first = RenderFilename.Build(slug, 3, 1, Timestamp);
        var second = RenderFilename.Build(slug, 3, 2, Timestamp + 60);

        await Assert.That(first[..DevicePrefixLength]).IsEqualTo(second[..DevicePrefixLength]);
        await Assert.That(first).StartsWith($"{slug}-");
    }

    [Test]
    [DisplayName("given a placement target when taking its screen identity then the placement wins over the view")]
    public async Task GivenAPlacementTargetWhenTakingItsScreenIdentityThenThePlacementWinsOverTheView()
    {
        var slideViewId = new SlideViewId(Guid.NewGuid());
        var target = new RenderTarget(new Uri("http://localhost/internal/slide"), "key", "weather", new ViewId(Guid.NewGuid()), slideViewId, 800, 480);

        var identity = RenderFilename.ScreenIdentityOf(target);

        await Assert.That(identity).IsEqualTo(slideViewId.Value.ToString("N"));
    }

    [Test]
    [DisplayName("given a view target without placement when taking its screen identity then the view is used")]
    public async Task GivenAViewTargetWithoutPlacementWhenTakingItsScreenIdentityThenTheViewIsUsed()
    {
        var viewId = new ViewId(Guid.NewGuid());
        var target = new RenderTarget(new Uri("http://localhost/internal/view"), "key", "weather", viewId, null, 800, 480);

        var identity = RenderFilename.ScreenIdentityOf(target);

        await Assert.That(identity).IsEqualTo(viewId.Value.ToString("N"));
    }
}
