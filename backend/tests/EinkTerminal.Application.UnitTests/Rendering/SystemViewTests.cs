using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Application.UnitTests.Support;

namespace EinkTerminal.Application.UnitTests.Rendering;

public sealed class SystemViewTests
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(1);

    [Test]
    [DisplayName("given a gap in the afternoon when building the sleeping screen then it is not night")]
    public async Task GivenAGapInTheAfternoonWhenBuildingTheSleepingScreenThenItIsNotNight()
    {
        var screen = SleepingScreen.FromLocalTimes(At(14, 12, 0), At(14, 14, 17), At(14, 13, 5, 42), "Agenda");

        await Assert.That(screen.From).IsEqualTo(new TimeOnly(12, 0));
        await Assert.That(screen.Until).IsEqualTo(new TimeOnly(14, 17));
        await Assert.That(screen.Now).IsEqualTo(new TimeOnly(13, 5));
        await Assert.That(screen.Night).IsFalse();
        await Assert.That(screen.NextSlideName).IsEqualTo("Agenda");
    }

    [Test]
    [DisplayName("given the next block is tomorrow when building the sleeping screen then it is night")]
    public async Task GivenTheNextBlockIsTomorrowWhenBuildingTheSleepingScreenThenItIsNight()
    {
        var screen = SleepingScreen.FromLocalTimes(At(14, 18, 0), At(15, 7, 0), At(14, 19, 0), null);

        await Assert.That(screen.Night).IsTrue();
    }

    [Test]
    [DisplayName("given a moment on the same day as the next block when checking night then only 22 to 6 counts")]
    [Arguments(22, true)]
    [Arguments(23, true)]
    [Arguments(0, true)]
    [Arguments(5, true)]
    [Arguments(6, false)]
    [Arguments(21, false)]
    public async Task GivenAMomentOnTheSameDayAsTheNextBlockWhenCheckingNightThenOnly22To6Counts(int hour, bool expected)
    {
        var night = SleepingScreen.IsNight(At(14, 23, 59), At(14, hour, 0));

        await Assert.That(night).IsEqualTo(expected);
    }

    [Test]
    [DisplayName("given a blank next slide name when building the sleeping screen then the name is left out")]
    public async Task GivenABlankNextSlideNameWhenBuildingTheSleepingScreenThenTheNameIsLeftOut()
    {
        var screen = SleepingScreen.FromLocalTimes(At(14, 9, 0), At(14, 10, 0), At(14, 9, 30), "  ");

        await Assert.That(screen.NextSlideName).IsNull();
    }

    [Test]
    [DisplayName("given seconds in the current moment when truncating then they are dropped and the offset kept")]
    public async Task GivenSecondsInTheCurrentMomentWhenTruncatingThenTheyAreDroppedAndTheOffsetKept()
    {
        var truncated = SleepingScreen.TruncateToMinute(At(14, 13, 5, 59));

        await Assert.That(truncated).IsEqualTo(At(14, 13, 5));
        await Assert.That(truncated.Offset).IsEqualTo(Offset);
    }

    [Test]
    [DisplayName("given each kind when reading the slug then it matches the render contract")]
    public async Task GivenEachKindWhenReadingTheSlugThenItMatchesTheRenderContract()
    {
        var sleeping = SystemView.Asleep(new SleepingScreen(new TimeOnly(9, 0), new TimeOnly(10, 0), new TimeOnly(9, 30), false, null));

        await Assert.That(SystemView.Pending().Slug).IsEqualTo("pending");
        await Assert.That(sleeping.Slug).IsEqualTo("sleeping");
        await Assert.That(SystemView.NothingScheduled(0).Slug).IsEqualTo("empty");
        await Assert.That(SystemView.Error("boom").Slug).IsEqualTo("error");
    }

    [Test]
    [DisplayName("given a nothing scheduled view when building its url then the app count is used")]
    public async Task GivenANothingScheduledViewWhenBuildingItsUrlThenTheAppCountIsUsed()
    {
        var url = SystemView.NothingScheduled(3).Url(new FakeInternalViewUrlBuilder(), "en");

        await Assert.That(url.Query).IsEqualTo("?apps=3");
    }

    [Test]
    [DisplayName("given a negative app count when creating the nothing scheduled view then it is zero")]
    public async Task GivenANegativeAppCountWhenCreatingTheNothingScheduledViewThenItIsZero()
    {
        var view = SystemView.NothingScheduled(-1);

        await Assert.That(view.AppCount).IsEqualTo(0);
    }

    private static DateTimeOffset At(int day, int hour, int minute, int second = 0) =>
        new(2026, 12, day, hour, minute, second, Offset);
}
