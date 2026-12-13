using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;

namespace EinkTerminal.Domain.UnitTests.Devices;

public sealed class QuickCycleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);

    [Test]
    public async Task Given_a_new_quick_cycle_when_created_then_it_is_disabled_with_the_default_timeout()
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
    public async Task Given_valid_settings_when_configured_then_the_views_keep_their_order()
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
    public async Task Given_more_than_the_maximum_views_when_configured_then_it_fails_with_too_many_views()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(QuickCycle.MaxViews + 1), 30);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.too_many_views");
    }

    [Test]
    public async Task Given_exactly_the_maximum_views_when_configured_then_it_succeeds()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(QuickCycle.MaxViews), 30);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task Given_a_view_twice_when_configured_then_it_fails_with_duplicate_views()
    {
        var cycle = QuickCycle.Create(DeviceId.New());
        var view = ViewId.New();

        var result = cycle.Configure(true, [view, ViewId.New(), view], 30);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.duplicate_views");
    }

    [Test]
    [Arguments(0)]
    [Arguments(9)]
    [Arguments(601)]
    [Arguments(-30)]
    public async Task Given_a_timeout_outside_the_range_when_configured_then_it_fails_with_timeout_out_of_range(int timeoutSeconds)
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(1), timeoutSeconds);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.timeout_out_of_range");
    }

    [Test]
    [Arguments(10)]
    [Arguments(600)]
    public async Task Given_a_timeout_on_the_edge_of_the_range_when_configured_then_it_succeeds(int timeoutSeconds)
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, NewViews(1), timeoutSeconds);

        await Assert.That(result.IsSuccess).IsTrue();
    }

    [Test]
    public async Task Given_an_invalid_configuration_when_configured_then_the_previous_settings_stay()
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
    public async Task Given_an_empty_view_list_when_configured_then_it_succeeds()
    {
        var cycle = QuickCycle.Create(DeviceId.New());

        var result = cycle.Configure(true, [], 30);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(cycle.OrderedViewIds().Count).IsEqualTo(0);
    }

    [Test]
    public async Task Given_no_earlier_press_when_pressed_then_the_first_view_is_shown()
    {
        var cycle = ConfiguredCycle(3, 30);

        var index = Press(cycle, Now, 3);

        await Assert.That(index).IsEqualTo(0);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    public async Task Given_a_press_within_the_window_when_pressed_again_then_the_next_view_is_shown()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = Press(cycle, Now.AddSeconds(20), 3);

        await Assert.That(index).IsEqualTo(1);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now.AddSeconds(20));
    }

    [Test]
    public async Task Given_the_last_view_within_the_window_when_pressed_again_then_it_wraps_to_the_first_view()
    {
        var cycle = ConfiguredCycle(2, 30);
        Press(cycle, Now, 2);
        Press(cycle, Now.AddSeconds(10), 2);

        var index = Press(cycle, Now.AddSeconds(20), 2);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    public async Task Given_a_press_exactly_at_the_timeout_when_pressed_again_then_it_still_counts_as_within_the_window()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = Press(cycle, Now.AddSeconds(30), 3);

        await Assert.That(index).IsEqualTo(1);
    }

    [Test]
    public async Task Given_a_press_after_the_window_when_pressed_again_then_the_cycle_restarts_at_the_first_view()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(10), 3);

        var index = Press(cycle, Now.AddSeconds(41), 3);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    public async Task Given_a_cycle_in_progress_when_reconfigured_then_the_next_press_starts_at_the_first_view()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(5), 3);

        cycle.Configure(true, NewViews(3), 30);
        var index = Press(cycle, Now.AddSeconds(10), 3);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    public async Task Given_fewer_available_views_than_the_index_when_pressed_within_the_window_then_it_wraps_within_the_available_views()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);
        Press(cycle, Now.AddSeconds(5), 3);

        var index = Press(cycle, Now.AddSeconds(10), 1);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    public async Task Given_a_last_press_in_the_future_when_checking_the_window_then_it_is_outside_the_window()
    {
        var inside = QuickCycle.IsWithinWindow(Now.AddSeconds(5), Now, 30);

        await Assert.That(inside).IsFalse();
    }

    [Test]
    public async Task Given_no_views_when_computing_the_next_index_then_it_is_zero()
    {
        var index = QuickCycle.NextIndex(4, Now, Now.AddSeconds(1), 30, 0);

        await Assert.That(index).IsEqualTo(0);
    }

    [Test]
    public async Task Given_a_cycle_when_asking_the_index_for_a_press_then_the_state_is_not_changed()
    {
        var cycle = ConfiguredCycle(3, 30);
        Press(cycle, Now, 3);

        var index = cycle.IndexForPressAt(Now.AddSeconds(5), 3);

        await Assert.That(index).IsEqualTo(1);
        await Assert.That(cycle.Index).IsEqualTo(0);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    public async Task Given_an_index_when_recording_a_press_then_the_index_and_time_are_stored()
    {
        var cycle = ConfiguredCycle(3, 30);

        cycle.RecordPress(2, Now);

        await Assert.That(cycle.Index).IsEqualTo(2);
        await Assert.That(cycle.LastPressAt).IsEqualTo(Now);
    }

    [Test]
    public async Task Given_a_press_that_was_not_recorded_when_pressed_again_then_the_same_view_is_tried_again()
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
