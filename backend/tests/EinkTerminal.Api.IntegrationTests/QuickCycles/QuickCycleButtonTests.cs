using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Testing;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

public sealed class QuickCycleButtonTests
{
    [Test]
    public async Task Given_a_failing_render_when_the_button_is_pressed_then_the_schedule_is_shown_and_the_cycle_is_unchanged()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(2);
            var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            api.RenderClient.Fails = true;

            var display = await PressButtonAsync(api, device);
            var cycle = await StoredCycleAsync(api, device);

            await Assert.That(display.Filename).StartsWith(FakeDeviceDisplayResolver.ContentPrefix);
            await Assert.That(display.RefreshRate).IsEqualTo(FakeDeviceDisplayResolver.RefreshRateSeconds);
            await Assert.That(cycle.Index).IsEqualTo(0);
            await Assert.That(cycle.LastPressAt).IsNull();
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_a_failed_press_when_the_render_works_again_then_the_same_view_is_shown()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(2);
            var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            await PressButtonAsync(api, device);
            api.Clock.Advance(TimeSpan.FromSeconds(5));
            api.RenderClient.Fails = true;
            await PressButtonAsync(api, device);
            api.RenderClient.Fails = false;
            api.Clock.Advance(TimeSpan.FromSeconds(5));

            var display = await PressButtonAsync(api, device);

            await Assert.That(display.Filename).StartsWith("cycle-2-");
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_a_view_removed_while_the_cycle_runs_when_the_button_is_pressed_again_then_it_is_skipped()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(3);
            var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            var first = await PressButtonAsync(api, device);
            await RemoveAppAsync(api, apps[1].Id);
            api.Clock.Advance(TimeSpan.FromSeconds(5));

            var second = await PressButtonAsync(api, device);

            await Assert.That(first.Filename).StartsWith("cycle-1-");
            await Assert.That(second.Filename).StartsWith("cycle-3-");
            await Assert.That(second.RefreshRate).IsEqualTo(30);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    [Test]
    public async Task Given_a_cycle_whose_views_are_all_removed_when_the_button_is_pressed_then_the_schedule_is_shown()
    {
        var api = await QuickCycleApi.StartAsync();
        try
        {
            var apps = await api.AddAppsAsync(1);
            var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
            await RemoveAppAsync(api, apps[0].Id);

            var display = await PressButtonAsync(api, device);

            await Assert.That(display.Filename).StartsWith(FakeDeviceDisplayResolver.ContentPrefix);
        }
        finally
        {
            await api.DisposeAsync();
        }
    }

    private static async Task<DisplayResult> PressButtonAsync(QuickCycleApi api, SeededDevice device)
    {
        using var client = api.CreateClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/display");
        request.Headers.Add("ID", device.MacAddress);
        request.Headers.Add("Access-Token", device.ApiKey);
        request.Headers.Add("Update-Source", "EXT1");

        using var response = await client.SendAsync(request);
        await Assert.That((int)response.StatusCode).IsEqualTo(200);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return new DisplayResult(
            json.RootElement.GetProperty("filename").GetString()!,
            json.RootElement.GetProperty("refresh_rate").GetInt32());
    }

    private static Task<QuickCycle> StoredCycleAsync(QuickCycleApi api, SeededDevice device) =>
        api.Database.QueryAsync(context => context.QuickCycles.AsNoTracking().SingleAsync(cycle => cycle.DeviceId == device.Id));

    private static async Task RemoveAppAsync(QuickCycleApi api, AppId appId)
    {
        await using var context = api.Database.CreateContext();
        var stored = await context.Apps.SingleAsync(app => app.Id == appId);
        context.Apps.Remove(stored);
        await context.SaveChangesAsync();
    }

    private sealed record DisplayResult(string Filename, int RefreshRate);
}
