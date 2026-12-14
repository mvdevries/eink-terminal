using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.QuickCycles;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Api.IntegrationTests.QuickCycles;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(ManageQuickCycleTests))]
public sealed class ManageQuickCycleTests(SharedDatabase shared)
{
    private static readonly DateTimeOffset Now = new(2026, 12, 14, 9, 0, 0, TimeSpan.Zero);
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private Device _device = null!;
    private List<App> _apps = [];

    public enum InvalidQuickCycle
    {
        DuplicateViews,
        TooManyViews,
        TimeoutOutOfRange,
    }

    private TestDatabase Database => shared.Database;

    private List<Guid> ViewIds => _apps.Select(app => app.Views[0].Id.Value).ToList();

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAndSeedAsync()
    {
        await Database.ResetAsync();
        _device = Device.Provision("AA:BB:CC:DD:EE:02", "og", "token", "QCY234", Now).Value;
        _apps = Enumerable.Range(1, 3).Select(NewApp).ToList();
        await Database.PersistAsync([_device, .. _apps]);
    }

    [Test]
    [DisplayName("given a device without a quick cycle when read then the defaults are returned")]
    public async Task GivenADeviceWithoutAQuickCycleWhenReadThenTheDefaultsAreReturned()
    {
        var result = await GetAsync();

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.Enabled).IsFalse();
        await Assert.That(result.Value.ViewIds.Count).IsEqualTo(0);
        await Assert.That(result.Value.TimeoutSeconds).IsEqualTo(QuickCycle.DefaultTimeoutSeconds);
    }

    [Test]
    [DisplayName("given valid settings when updated then they are stored in order and read back")]
    public async Task GivenValidSettingsWhenUpdatedThenTheyAreStoredInOrderAndReadBack()
    {
        var ordered = new List<Guid> { ViewIds[2], ViewIds[0], ViewIds[1] };

        var updated = await UpdateAsync(new QuickCycleSettings(true, ordered, 45));
        var read = await GetAsync();

        await Assert.That(updated.IsSuccess).IsTrue();
        await Assert.That(read.Value.Enabled).IsTrue();
        await Assert.That(read.Value.ViewIds.SequenceEqual(ordered)).IsTrue();
        await Assert.That(read.Value.TimeoutSeconds).IsEqualTo(45);
    }

    [Test]
    [DisplayName("given an existing quick cycle when updated again then the views are replaced")]
    public async Task GivenAnExistingQuickCycleWhenUpdatedAgainThenTheViewsAreReplaced()
    {
        await UpdateAsync(new QuickCycleSettings(true, ViewIds, 30));

        var updated = await UpdateAsync(new QuickCycleSettings(false, [ViewIds[1]], 60));
        var read = await GetAsync();
        var cycles = await Database.QueryAsync(context => context.QuickCycles.AsNoTracking().CountAsync());

        await Assert.That(updated.IsSuccess).IsTrue();
        await Assert.That(read.Value.Enabled).IsFalse();
        await Assert.That(read.Value.ViewIds.SequenceEqual(new[] { ViewIds[1] })).IsTrue();
        await Assert.That(cycles).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an unknown device when read then it is not found")]
    public async Task GivenAnUnknownDeviceWhenReadThenItIsNotFound()
    {
        var result = await GetAsync(Guid.CreateVersion7());

        await Assert.That(result.Error.Code).IsEqualTo("device.not_found");
    }

    [Test]
    [DisplayName("given an unknown device when updated then it is not found")]
    public async Task GivenAnUnknownDeviceWhenUpdatedThenItIsNotFound()
    {
        var result = await UpdateAsync(new QuickCycleSettings(true, ViewIds, 30), Guid.CreateVersion7());

        await Assert.That(result.Error.Code).IsEqualTo("device.not_found");
    }

    [Test]
    [DisplayName("given a view that does not exist when updated then it fails with view not found")]
    public async Task GivenAViewThatDoesNotExistWhenUpdatedThenItFailsWithViewNotFound()
    {
        var result = await UpdateAsync(new QuickCycleSettings(true, [ViewIds[0], Guid.CreateVersion7()], 30));

        await Assert.That(result.Error.Code).IsEqualTo("quick_cycle.view_not_found");
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
    }

    [Test]
    [DisplayName("given invalid settings when updated then the domain error is returned and nothing is stored")]
    [Arguments(InvalidQuickCycle.DuplicateViews, "quick_cycle.duplicate_views")]
    [Arguments(InvalidQuickCycle.TooManyViews, "quick_cycle.too_many_views")]
    [Arguments(InvalidQuickCycle.TimeoutOutOfRange, "quick_cycle.timeout_out_of_range")]
    public async Task GivenInvalidSettingsWhenUpdatedThenTheDomainErrorIsReturnedAndNothingIsStored(InvalidQuickCycle invalid, string expectedCode)
    {
        var result = await UpdateAsync(InvalidSettings(invalid));
        var cycles = await Database.QueryAsync(context => context.QuickCycles.AsNoTracking().CountAsync());

        await Assert.That(result.Error.Code).IsEqualTo(expectedCode);
        await Assert.That(result.Error.Type).IsEqualTo(ErrorType.Invalid);
        await Assert.That(cycles).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given a quick cycle when its view is removed then the view leaves the cycle")]
    public async Task GivenAQuickCycleWhenItsViewIsRemovedThenTheViewLeavesTheCycle()
    {
        await UpdateAsync(new QuickCycleSettings(true, ViewIds, 30));

        await RemoveAppAsync(0);
        var read = await GetAsync();

        await Assert.That(read.Value.ViewIds.SequenceEqual(ViewIds.Skip(1))).IsTrue();
    }

    private QuickCycleSettings InvalidSettings(InvalidQuickCycle invalid) => invalid switch
    {
        InvalidQuickCycle.DuplicateViews => new QuickCycleSettings(true, [ViewIds[0], ViewIds[0]], 30),
        InvalidQuickCycle.TooManyViews => new QuickCycleSettings(true, Enumerable.Range(0, QuickCycle.MaxViews + 1).Select(_ => Guid.CreateVersion7()).ToList(), 30),
        _ => new QuickCycleSettings(true, ViewIds, 5),
    };

    private async Task<Result<QuickCycleSettings>> GetAsync(Guid? deviceId = null)
    {
        await using var context = Database.CreateContext();
        return await new ManageQuickCycle(context).GetAsync(deviceId ?? _device.Id.Value, CancellationToken.None);
    }

    private async Task<Result<QuickCycleSettings>> UpdateAsync(QuickCycleSettings settings, Guid? deviceId = null)
    {
        await using var context = Database.CreateContext();
        return await new ManageQuickCycle(context).UpdateAsync(deviceId ?? _device.Id.Value, settings, CancellationToken.None);
    }

    private async Task RemoveAppAsync(int index)
    {
        await using var context = Database.CreateContext();
        var appId = _apps[index].Id;
        var stored = await context.Apps.SingleAsync(app => app.Id == appId);
        context.Apps.Remove(stored);
        await context.SaveChangesAsync();
    }

    private static App NewApp(int number)
    {
        var slug = $"cycle-{number}";
        var app = App.CreateOk(slug, slug, "1.0.0", $"/apps/{slug}", JsonDocument.Parse("{}"), Source);
        app.ReplaceViews([View.Create("main", slug, Template.Full, "index.html")]);
        return app;
    }
}
