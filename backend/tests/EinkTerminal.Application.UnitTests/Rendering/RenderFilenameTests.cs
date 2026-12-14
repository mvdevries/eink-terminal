using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class RenderFilenameTests
{
    private const string FirstContentHash = "abcdef1234567890";
    private const string SecondContentHash = "0123456789fedcba";
    private const long Timestamp = 1_700_000_000;
    private const int DevicePrefixLength = 13;

    [Test]
    [DisplayName("given a short slug when building then the screen key is exactly thirteen characters starting with the slug")]
    public async Task GivenAShortSlugWhenBuildingThenTheScreenKeyIsExactlyThirteenCharactersStartingWithTheSlug()
    {
        var filename = RenderFilename.Build("weer", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename[..DevicePrefixLength]).StartsWith("weer-");
        await Assert.That(filename[DevicePrefixLength]).IsEqualTo('-');
    }

    [Test]
    [DisplayName("given a long slug when building then the slug is shortened and the screen key is still thirteen characters")]
    public async Task GivenALongSlugWhenBuildingThenTheSlugIsShortenedAndTheScreenKeyIsStillThirteenCharacters()
    {
        var filename = RenderFilename.Build("binnentemperatuur", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename[..DevicePrefixLength]).StartsWith("binnente-");
        await Assert.That(filename[DevicePrefixLength]).IsEqualTo('-');
    }

    [Test]
    [DisplayName("given two content hashes of the same screen when building then the first thirteen characters are equal")]
    public async Task GivenTwoContentHashesOfTheSameScreenWhenBuildingThenTheFirstThirteenCharactersAreEqual()
    {
        var first = RenderFilename.Build("weer", "screen-a", FirstContentHash, Timestamp);
        var second = RenderFilename.Build("weer", "screen-a", SecondContentHash, Timestamp + 600);

        await Assert.That(second[..DevicePrefixLength]).IsEqualTo(first[..DevicePrefixLength]);
        await Assert.That(second).IsNotEqualTo(first);
    }

    [Test]
    [DisplayName("given two screens with the same slug when building then the first thirteen characters differ")]
    public async Task GivenTwoScreensWithTheSameSlugWhenBuildingThenTheFirstThirteenCharactersDiffer()
    {
        var first = RenderFilename.Build("weer", "screen-a", FirstContentHash, Timestamp);
        var second = RenderFilename.Build("weer", "screen-b", FirstContentHash, Timestamp);

        await Assert.That(second[..DevicePrefixLength]).IsNotEqualTo(first[..DevicePrefixLength]);
    }

    [Test]
    [DisplayName("given any slug when building then the filename stays within the device limit")]
    [Arguments("weer")]
    [Arguments("binnentemperatuur")]
    [Arguments("a-very-long-application-slug")]
    [Arguments("pending")]
    [Arguments("   ")]
    public async Task GivenAnySlugWhenBuildingThenTheFilenameStaysWithinTheDeviceLimit(string slug)
    {
        var filename = RenderFilename.Build(slug, "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename.Length <= RenderFilename.MaxLength).IsTrue();
    }

    [Test]
    [DisplayName("given a timestamp when building then it forms the last ten characters")]
    public async Task GivenATimestampWhenBuildingThenItFormsTheLastTenCharacters()
    {
        var filename = RenderFilename.Build("weer", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename[^RenderFilename.TimestampLength..]).IsEqualTo("1700000000");
    }

    [Test]
    [DisplayName("given a small timestamp when building then it is padded to ten digits")]
    public async Task GivenASmallTimestampWhenBuildingThenItIsPaddedToTenDigits()
    {
        var filename = RenderFilename.Build("weer", "screen-a", FirstContentHash, 42);

        await Assert.That(filename[^RenderFilename.TimestampLength..]).IsEqualTo("0000000042");
    }

    [Test]
    [DisplayName("given a content hash when building then a short part of it sits between screen key and timestamp")]
    public async Task GivenAContentHashWhenBuildingThenAShortPartOfItSitsBetweenScreenKeyAndTimestamp()
    {
        var filename = RenderFilename.Build("weer", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename).IsEqualTo($"{RenderFilename.ScreenKey("weer", "screen-a")}-abcde-1700000000");
    }

    [Test]
    [DisplayName("given an empty slug when building then the screen key falls back to view")]
    public async Task GivenAnEmptySlugWhenBuildingThenTheScreenKeyFallsBackToView()
    {
        var filename = RenderFilename.Build("   ", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename).StartsWith("view-");
    }

    [Test]
    [DisplayName("given a slug with unsafe characters when building then only lowercase letters digits and dashes remain")]
    public async Task GivenASlugWithUnsafeCharactersWhenBuildingThenOnlyLowercaseLettersDigitsAndDashesRemain()
    {
        var filename = RenderFilename.Build("Weer & Wind!", "screen-a", FirstContentHash, Timestamp);

        await Assert.That(filename.All(character => char.IsAsciiLetterLower(character) || char.IsAsciiDigit(character) || character == '-')).IsTrue();
    }

    [Test]
    [DisplayName("given a system screen when building twice with other content then the screen key stays the same")]
    [Arguments("pending")]
    [Arguments("sleeping")]
    [Arguments("empty")]
    [Arguments("error")]
    public async Task GivenASystemScreenWhenBuildingTwiceWithOtherContentThenTheScreenKeyStaysTheSame(string slug)
    {
        var target = new RenderTarget(new Uri("http://localhost/internal/system"), "key", slug, null, null, 800, 480);
        var identity = RenderFilename.ScreenIdentityOf(target);

        var first = RenderFilename.Build(slug, identity, FirstContentHash, Timestamp);
        var second = RenderFilename.Build(slug, identity, SecondContentHash, Timestamp + 60);

        await Assert.That(first[..DevicePrefixLength]).IsEqualTo(second[..DevicePrefixLength]);
        await Assert.That(first).StartsWith($"{slug}-");
    }

    [Test]
    [DisplayName("given a placement target when taking its screen identity then the placement wins over the view")]
    public async Task GivenAPlacementTargetWhenTakingItsScreenIdentityThenThePlacementWinsOverTheView()
    {
        var slideViewId = new SlideViewId(Guid.NewGuid());
        var target = new RenderTarget(new Uri("http://localhost/internal/slide"), "key", "weer", new ViewId(Guid.NewGuid()), slideViewId, 800, 480);

        var identity = RenderFilename.ScreenIdentityOf(target);

        await Assert.That(identity).IsEqualTo(slideViewId.Value.ToString("N"));
    }

    [Test]
    [DisplayName("given a view target without placement when taking its screen identity then the view is used")]
    public async Task GivenAViewTargetWithoutPlacementWhenTakingItsScreenIdentityThenTheViewIsUsed()
    {
        var viewId = new ViewId(Guid.NewGuid());
        var target = new RenderTarget(new Uri("http://localhost/internal/view"), "key", "weer", viewId, null, 800, 480);

        var identity = RenderFilename.ScreenIdentityOf(target);

        await Assert.That(identity).IsEqualTo(viewId.Value.ToString("N"));
    }
}
