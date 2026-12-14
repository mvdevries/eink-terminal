using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Testing;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

[ClassDataSource<QuickCycleApi>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(QuickCycleButtonTests))]
public sealed class QuickCycleButtonTests(QuickCycleApi api)
{
    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public Task ResetAsync() => api.ResetAsync();

    [Test]
    [DisplayName("given a failing render when the button is pressed then the schedule is shown and the cycle is unchanged")]
    public async Task GivenAFailingRenderWhenTheButtonIsPressedThenTheScheduleIsShownAndTheCycleIsUnchanged()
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

    [Test]
    [DisplayName("given a failed press when the render works again then the same view is shown")]
    public async Task GivenAFailedPressWhenTheRenderWorksAgainThenTheSameViewIsShown()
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

    [Test]
    [DisplayName("given a view removed while the cycle runs when the button is pressed again then it is skipped")]
    public async Task GivenAViewRemovedWhileTheCycleRunsWhenTheButtonIsPressedAgainThenItIsSkipped()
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

    [Test]
    [DisplayName("given a cycle whose views are all removed when the button is pressed then the schedule is shown")]
    public async Task GivenACycleWhoseViewsAreAllRemovedWhenTheButtonIsPressedThenTheScheduleIsShown()
    {
        var apps = await api.AddAppsAsync(1);
        var device = await api.AddDeviceAsync(claimed: true, cycleEnabled: true, apps);
        await RemoveAppAsync(api, apps[0].Id);

        var display = await PressButtonAsync(api, device);

        await Assert.That(display.Filename).StartsWith(FakeDeviceDisplayResolver.ContentPrefix);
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
