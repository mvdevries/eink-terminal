using EinkTerminal.Api.Endpoints.Internal;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class SleepingViewTests
{
    [Test]
    [DisplayName("given a valid time when parsing then it is returned")]
    [Arguments("00:00")]
    [Arguments("07:05")]
    [Arguments("23:59")]
    public async Task GivenAValidTimeWhenParsingThenItIsReturned(string value)
    {
        var parsed = SleepingView.ParseTime(value);

        await Assert.That(parsed).IsNotNull();
        await Assert.That(SleepingView.Format(parsed)).IsEqualTo(value);
    }

    [Test]
    [DisplayName("given an invalid time when parsing then null is returned")]
    [Arguments("24:00")]
    [Arguments("7:05")]
    [Arguments("07:60")]
    [Arguments("07:05\n")]
    [Arguments("07:05:00")]
    [Arguments(" 07:05")]
    [Arguments("")]
    [Arguments(null)]
    public async Task GivenAnInvalidTimeWhenParsingThenNullIsReturned(string? value)
    {
        var parsed = SleepingView.ParseTime(value);

        await Assert.That(parsed).IsNull();
    }

    [Test]
    [DisplayName("given now halfway when calculating progress then the fraction is half")]
    public async Task GivenNowHalfwayWhenCalculatingProgressThenTheFractionIsHalf()
    {
        var progress = SleepingView.Progress(Time("10:00"), Time("12:00"), Time("11:00"));

        await Assert.That(progress).IsEqualTo(0.5);
    }

    [Test]
    [DisplayName("given a window over midnight when now is before midnight then progress counts across midnight")]
    public async Task GivenAWindowOverMidnightWhenNowIsBeforeMidnightThenProgressCountsAcrossMidnight()
    {
        var progress = SleepingView.Progress(Time("22:00"), Time("06:00"), Time("02:00"));

        await Assert.That(progress).IsEqualTo(0.5);
    }

    [Test]
    [DisplayName("given a window over midnight when now is at the start then progress is zero")]
    public async Task GivenAWindowOverMidnightWhenNowIsAtTheStartThenProgressIsZero()
    {
        var progress = SleepingView.Progress(Time("22:00"), Time("06:00"), Time("22:00"));

        await Assert.That(progress).IsEqualTo(0.0);
    }

    [Test]
    [DisplayName("given now outside the window when calculating progress then it is clamped to one")]
    public async Task GivenNowOutsideTheWindowWhenCalculatingProgressThenItIsClampedToOne()
    {
        var progress = SleepingView.Progress(Time("22:00"), Time("06:00"), Time("12:00"));

        await Assert.That(progress).IsEqualTo(1.0);
    }

    [Test]
    [DisplayName("given equal from and until when calculating progress then it is zero")]
    public async Task GivenEqualFromAndUntilWhenCalculatingProgressThenItIsZero()
    {
        var progress = SleepingView.Progress(Time("10:00"), Time("10:00"), Time("10:30"));

        await Assert.That(progress).IsEqualTo(0.0);
    }

    [Test]
    [DisplayName("given a missing time when calculating progress then it is zero")]
    public async Task GivenAMissingTimeWhenCalculatingProgressThenItIsZero()
    {
        var progress = SleepingView.Progress(Time("10:00"), null, Time("10:30"));

        await Assert.That(progress).IsEqualTo(0.0);
    }

    [Test]
    [DisplayName("given a next slide without night when building the subtext then next precedes the update time")]
    public async Task GivenANextSlideWithoutNightWhenBuildingTheSubtextThenNextPrecedesTheUpdateTime()
    {
        var view = SleepingView.Parse("10:00", "12:00", "10:30", "false", "Agenda", SystemViewTexts.Dutch);

        await Assert.That(view.SubText).IsEqualTo("daarna: Agenda · laatst bijgewerkt 10:30");
    }

    [Test]
    [DisplayName("given night without next when building the subtext then only the update time is shown")]
    public async Task GivenNightWithoutNextWhenBuildingTheSubtextThenOnlyTheUpdateTimeIsShown()
    {
        var view = SleepingView.Parse("23:00", "07:00", "23:00", "TRUE", null, SystemViewTexts.Dutch);

        await Assert.That(view.Night).IsTrue();
        await Assert.That(view.SubText).IsEqualTo("laatst bijgewerkt 23:00");
    }

    [Test]
    [DisplayName("given a very long next slide name when parsing then it is shortened with an ellipsis")]
    public async Task GivenAVeryLongNextSlideNameWhenParsingThenItIsShortenedWithAnEllipsis()
    {
        var view = SleepingView.Parse("10:00", "12:00", "10:30", "false", new string('a', 80), SystemViewTexts.Dutch);

        await Assert.That(view.Next!.Length).IsEqualTo(30);
        await Assert.That(view.Next.EndsWith('…')).IsTrue();
    }

    [Test]
    [DisplayName("given a blank next slide when parsing then it is ignored")]
    public async Task GivenABlankNextSlideWhenParsingThenItIsIgnored()
    {
        var view = SleepingView.Parse("10:00", "12:00", "10:30", "false", "   ", SystemViewTexts.Dutch);

        await Assert.That(view.Next).IsNull();
    }

    private static TimeOnly? Time(string value) => SleepingView.ParseTime(value);
}
