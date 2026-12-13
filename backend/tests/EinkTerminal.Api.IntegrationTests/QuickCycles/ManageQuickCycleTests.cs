using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.QuickCycles;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

public sealed class ManageQuickCycleTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    [Test]
    public async Task Given_a_device_without_a_quick_cycle_when_read_then_the_defaults_are_returned()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.GetAsync();

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Enabled).IsFalse();
        await Assert.That(result.Value.ViewIds.Count).IsEqualTo(0);
        await Assert.That(result.Value.TimeoutSeconds).IsEqualTo(QuickCycle.DefaultTimeoutSeconds);
    }

    [Test]
    public async Task Given_valid_settings_when_updated_then_they_are_stored_in_order_and_read_back()
    {
        await using var scenario = await Scenario.CreateAsync();
        var ordered = new List<Guid> { scenario.ViewIds[2], scenario.ViewIds[0], scenario.ViewIds[1] };

        var updated = await scenario.UpdateAsync(new QuickCycleSettings(true, ordered, 45));
        var read = await scenario.GetAsync();

        await Assert.That(updated.IsSuccess).IsTrue();
        await Assert.That(read.Value.Enabled).IsTrue();
        await Assert.That(read.Value.ViewIds.SequenceEqual(ordered)).IsTrue();
        await Assert.That(read.Value.TimeoutSeconds).IsEqualTo(45);
    }

    [Test]
    public async Task Given_an_existing_quick_cycle_when_updated_again_then_the_views_are_replaced()
    {
        await using var scenario = await Scenario.CreateAsync();
        await scenario.UpdateAsync(new QuickCycleSettings(true, scenario.ViewIds, 30));

        var updated = await scenario.UpdateAsync(new QuickCycleSettings(false, [scenario.ViewIds[1]], 60));
        var read = await scenario.GetAsync();
        var cycles = await scenario.Database.QueryAsync(context => context.QuickCycles.AsNoTracking().CountAsync());

        await Assert.That(updated.IsSuccess).IsTrue();
        await Assert.That(read.Value.Enabled).IsFalse();
        await Assert.That(read.Value.ViewIds.SequenceEqual(new[] { scenario.ViewIds[1] })).IsTrue();
        await Assert.That(cycles).IsEqualTo(1);
    }

    [Test]
    public async Task Given_an_unknown_device_when_read_then_it_is_not_found()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.GetAsync(Guid.CreateVersion7());

        await Assert.That(result.Error.Code).IsEqualTo("device.not_found");
    }

    [Test]
    public async Task Given_an_unknown_device_when_updated_then_it_is_not_found()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.UpdateAsync(new QuickCycleSettings(true, scenario.ViewIds, 30), Guid.CreateVersion7());

        await Assert.That(result.Error.Code).IsEqualTo("device.not_found");
    }

    [Test]
    public async Task Given_a_view_that_does_not_exist_when_updated_then_it_fails_with_view_not_found()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.UpdateAsync(new QuickCycleSettings(true, [scenario.ViewIds[0], Guid.CreateVersion7()], 30));

        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.view_not_found");
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
    }

    [Test]
    public async Task Given_a_view_twice_when_updated_then_it_fails_with_duplicate_views()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.UpdateAsync(new QuickCycleSettings(true, [scenario.ViewIds[0], scenario.ViewIds[0]], 30));

        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.duplicate_views");
    }

    [Test]
    public async Task Given_more_than_twenty_views_when_updated_then_it_fails_with_too_many_views()
    {
        await using var scenario = await Scenario.CreateAsync();
        var tooMany = Enumerable.Range(0, QuickCycle.MaxViews + 1).Select(_ => Guid.CreateVersion7()).ToList();

        var result = await scenario.UpdateAsync(new QuickCycleSettings(true, tooMany, 30));

        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.too_many_views");
    }

    [Test]
    public async Task Given_a_timeout_out_of_range_when_updated_then_it_fails_and_nothing_is_stored()
    {
        await using var scenario = await Scenario.CreateAsync();

        var result = await scenario.UpdateAsync(new QuickCycleSettings(true, scenario.ViewIds, 5));
        var cycles = await scenario.Database.QueryAsync(context => context.QuickCycles.AsNoTracking().CountAsync());

        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.timeout_out_of_range");
        await Assert.That(cycles).IsEqualTo(0);
    }

    [Test]
    public async Task Given_a_quick_cycle_when_its_view_is_removed_then_the_view_leaves_the_cycle()
    {
        await using var scenario = await Scenario.CreateAsync();
        await scenario.UpdateAsync(new QuickCycleSettings(true, scenario.ViewIds, 30));

        await scenario.RemoveAppAsync(0);
        var read = await scenario.GetAsync();

        await Assert.That(read.Value.ViewIds.SequenceEqual(scenario.ViewIds.Skip(1))).IsTrue();
    }

    private sealed class Scenario : IAsyncDisposable
    {
        private Scenario(TestDatabase database, Device device, List<App> apps)
        {
            Database = database;
            Device = device;
            Apps = apps;
        }

        public TestDatabase Database { get; }

        public Device Device { get; }

        public List<App> Apps { get; }

        public List<Guid> ViewIds => Apps.Select(app => app.Views[0].Id.Value).ToList();

        public static async Task<Scenario> CreateAsync()
        {
            var postgres = await SharedTestContainers.Postgres.Value;
            var database = await TestDatabase.CreateAsync(postgres.GetConnectionString());
            var device = Device.Provision("AA:BB:CC:DD:EE:02", "og", "token", "QCY234", Now).Value;
            var apps = Enumerable.Range(1, 3).Select(NewApp).ToList();
            await database.PersistAsync([device, .. apps]);
            return new Scenario(database, device, apps);
        }

        public async Task<Result<QuickCycleSettings>> GetAsync(Guid? deviceId = null)
        {
            await using var context = Database.CreateContext();
            return await new ManageQuickCycle(context).GetAsync(deviceId ?? Device.Id.Value, CancellationToken.None);
        }

        public async Task<Result<QuickCycleSettings>> UpdateAsync(QuickCycleSettings settings, Guid? deviceId = null)
        {
            await using var context = Database.CreateContext();
            return await new ManageQuickCycle(context).UpdateAsync(deviceId ?? Device.Id.Value, settings, CancellationToken.None);
        }

        public async Task RemoveAppAsync(int index)
        {
            await using var context = Database.CreateContext();
            var appId = Apps[index].Id;
            var stored = await context.Apps.SingleAsync(app => app.Id == appId);
            context.Apps.Remove(stored);
            await context.SaveChangesAsync();
        }

        public async ValueTask DisposeAsync() => await Database.DropAsync();

        private static App NewApp(int number)
        {
            var slug = $"cycle-{number}";
            var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), Source);
            app.ReplaceViews([View.Create("main", slug, Template.Full, "index.html")]);
            return app;
        }
    }
}
