using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class QuickCycleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    [DisplayName("given a new quick cycle when created then it is disabled with the default timeout")]
    public async Task GivenANewQuickCycleWhenCreatedThenItIsDisabledWithTheDefaultTimeout()
    {
        var deviceId = DeviceId.New();

        var cycle = QuickCycle.Create(deviceId);

        await Assert.That(cycle.DeviceId).IsEqualTo(deviceId);
        await Assert.That(cycle.Enabled).IsFalse();
        await Assert.That(cycle.TimeoutSeconds).IsEqualTo(QuickCycle.DefaultTimeoutSeconds);
        await Assert.That(cycle.OrderedViewIds().Count).IsEqualTo(0);
        await Assert.That(cycle.LastPressAt).IsNull();
    }

    [Test]
    [DisplayName("given valid settings when configured then the views keep their order")]
    public async Task GivenValidSettingsWhenConfiguredThenTheViewsKeepTheirOrder()
    {
        var cycle = QuickCycle.Create(DeviceId.New());
        var views = NewViews(3);

        var result = cycle.Configure(true, views, 45);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(cycle.Enabled).IsTrue();
        await Assert.That(cycle.TimeoutSeconds).IsEqualTo(45);
        await Assert.That(cycle.OrderedViewIds().SequenceEqual(views)).IsTrue();
    }

    [Test]
    [DisplayName("given more than the maximum views when configured then it fails with too many views")]
    public async Task GivenMoreThanTheMaximumViewsWhenConfiguredThenItFailsWithTooManyViews()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(QuickCycle.MaxViews + 1), 30);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.too_many_views");
    }

    [Test]
    [DisplayName("given exactly the maximum views when configured then it succeeds")]
    public async Task GivenExactlyTheMaximumViewsWhenConfiguredThenItSucceeds()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(QuickCycle.MaxViews), 30);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given a view twice when configured then it fails with duplicate views")]
    public async Task GivenAViewTwiceWhenConfiguredThenItFailsWithDuplicateViews()
    {
        var cycle = QuickCycle.Create(DeviceId.New());
        var view = ViewId.New();

        var result = cycle.Configure(true, [view, ViewId.New(), view], 30);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.duplicate_views");
    }

    [Test]
    [DisplayName("given a timeout outside the range when configured then it fails with timeout out of range")]
    [Arguments(0)]
    [Arguments(9)]
    [Arguments(601)]
    [Arguments(-30)]
    public async Task GivenATimeoutOutsideTheRangeWhenConfiguredThenItFailsWithTimeoutOutOfRange(int timeoutSeconds)
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(1), timeoutSeconds);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.timeout_out_of_range");
    }

    [Test]
    [DisplayName("given a timeout on the edge of the range when configured then it succeeds")]
    [Arguments(10)]
    [Arguments(600)]
    public async Task GivenATimeoutOnTheEdgeOfTheRangeWhenConfiguredThenItSucceeds(int timeoutSeconds)
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(1), timeoutSeconds);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    [DisplayName("given an invalid configuration when configured then the previous settings stay")]
    public async Task GivenAnInvalidConfigurationWhenConfiguredThenThePreviousSettingsStay()
    {
        var cycle = QuickCycle.Create(DeviceId.New());
        var views = NewViews(2);
        cycle.Configure(true, views, 60);

        cycle.Configure(false, NewViews(1), 5);

        await Assert.That(cycle.Enabled).IsTrue();
        await Assert.That(cycle.TimeoutSeconds).IsEqualTo(60);
        await Assert.That(cycle.OrderedViewIds().SequenceEqual(views)).IsTrue();
    }

    [Test]
    [DisplayName("given an empty view list when configured then it succeeds")]
    public async Task GivenAnEmptyViewListWhenConfiguredThenItSucceeds()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, [], 30);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(cycle.OrderedViewIds().Count).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given no earlier press when pressed then the first view is shown")]
    public async Task GivenNoEarlierPressWhenPressedThenTheFirstViewIsShown()
    {
        var cycle = ConfiguredCycle(3, 30);

        var index = Press(cycle, Now, 3);

        await Assert.That(index).IsEqualTo(0);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    [DisplayName("given a press within the window when pressed again then the next view is shown")]
    public async Task GivenAPressWithinTheWindowWhenPressedAgainThenTheNextViewIsShown()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = Press(cycle, Now.AddSeconds(20), 3);

        await Assert.That(index).IsEqualTo(1);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now.AddSeconds(20));
    }

    [Test]
    [DisplayName("given the last view within the window when pressed again then it wraps to the first view")]
    public async Task GivenTheLastViewWithinTheWindowWhenPressedAgainThenItWrapsToTheFirstView()
    {
        var cycle = ConfiguredCycle(2, 30);
        Press(cycle, Now, 2);
        Press(cycle, Now.AddSeconds(10), 2);

        var index = Press(cycle, Now.AddSeconds(20), 2);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a press exactly at the timeout when pressed again then it still counts as within the window")]
    public async Task GivenAPressExactlyAtTheTimeoutWhenPressedAgainThenItStillCountsAsWithinTheWindow()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = Press(cycle, Now.AddSeconds(30), 3);

        await Assert.That(index).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given a press after the window when pressed again then the cycle restarts at the first view")]
    public async Task GivenAPressAfterTheWindowWhenPressedAgainThenTheCycleRestartsAtTheFirstView()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(10), 3);

        var index = Press(cycle, Now.AddSeconds(41), 3);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a cycle in progress when reconfigured then the next press starts at the first view")]
    public async Task GivenACycleInProgressWhenReconfiguredThenTheNextPressStartsAtTheFirstView()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(5), 3);

        cycle.Configure(true, NewViews(3), 30);
        var index = Press(cycle, Now.AddSeconds(10), 3);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given fewer available views than the index when pressed within the window then it wraps within the available views")]
    public async Task GivenFewerAvailableViewsThanTheIndexWhenPressedWithinTheWindowThenItWrapsWithinTheAvailableViews()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(5), 3);

        var index = Press(cycle, Now.AddSeconds(10), 1);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a last press in the future when checking the window then it is outside the window")]
    public async Task GivenALastPressInTheFutureWhenCheckingTheWindowThenItIsOutsideTheWindow()
    {
        var inside = QuickCycle.IsWithinWindow(Now.AddSeconds(5), Now, 30);

        await Assert.That(inside).IsFalse();
    }

    [Test]
    [DisplayName("given no views when computing the next index then it is zero")]
    public async Task GivenNoViewsWhenComputingTheNextIndexThenItIsZero()
    {
        var index = QuickCycle.NextIndex(4, Now, Now.AddSeconds(1), 30, 0);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a cycle when asking the index for a press then the state is not changed")]
    public async Task GivenACycleWhenAskingTheIndexForAPressThenTheStateIsNotChanged()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = cycle.IndexForPressAt(Now.AddSeconds(5), 3);

        await Assert.That(index).IsEqualTo(1);
        await Assert.That(cycle.Index).IsEqualTo(0);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    [DisplayName("given an index when recording a press then the index and time are stored")]
    public async Task GivenAnIndexWhenRecordingAPressThenTheIndexAndTimeAreStored()
    {
        var cycle = ConfiguredCycle(3, 30);

        cycle.RecordPress(2, Now);

        await Assert.That(cycle.Index).IsEqualTo(2);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    [DisplayName("given a press that was not recorded when pressed again then the same view is tried again")]
    public async Task GivenAPressThatWasNotRecordedWhenPressedAgainThenTheSameViewIsTriedAgain()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var failed = cycle.IndexForPressAt(Now.AddSeconds(5), 3);
        var retried = cycle.IndexForPressAt(Now.AddSeconds(10), 3);

        await Assert.That(retried).IsEqualTo(failed);
    }

    private static int Press(QuickCycle cycle, DateTimeOffset now, int availableCount)
    {
        var index = cycle.IndexForPressAt(now, availableCount);
        cycle.RecordPress(index, now);
        return index;
    }

    private static QuickCycle ConfiguredCycle(int viewCount, int timeoutSeconds)
    {
        var cycle = QuickCycle.Create(DeviceId.New());
        cycle.Configure(true, NewViews(viewCount), timeoutSeconds);
        return cycle;
    }

    private static List<ViewId> NewViews(int count) =>
        Enumerable.Range(0, count).Select(_ => ViewId.New()).ToList();
}
