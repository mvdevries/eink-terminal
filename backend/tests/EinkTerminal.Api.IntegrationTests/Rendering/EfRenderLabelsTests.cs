using System.Text.Json;
using EinkTerminal.Api.IntegrationTests.Fixtures;
using EinkTerminal.Application.Features.Rendering;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Rendering;
using EinkTerminal.Testing;

namespace EinkTerminal.Api.IntegrationTests.Rendering;

[ClassDataSource<SharedDatabase>(Shared = SharedType.PerClass)]
[NotInParallel(nameof(EfRenderLabelsTests))]
public sealed class EfRenderLabelsTests(SharedDatabase shared)
{
    private static readonly AppSource Source = new(SourceType.Zip, "app.zip", DateTimeOffset.UnixEpoch);

    private App _app = null!;
    private SlideViewId _slideViewId;

    private TestDatabase Database => shared.Database;

    [TUnit.Core.Before(TUnit.Core.HookType.Test)]
    public async Task ResetAndSeedAsync()
    {
        await Database.ResetAsync();
        _app = App.CreateOk("weather", "Weather", "1.0.0", "/apps/weather", JsonDocument.Parse("{}"), Source);
        _app.ReplaceViews([View.Create("today", "Today", default, "today.html")]);
        var device = Device.Provision("AA:BB:CC:00:10:01", Device.DefaultModel, new PassthroughSecretProtector().Protect("test-key"), "LBL001", DateTimeOffset.UnixEpoch).Value;
        var schedule = Schedule.Create(device.Id);
        var plan = DayPlan.Create(schedule.Id, "Workday").Value;
        var block = plan.AddBlock(new TimeOnly(7, 0), new TimeOnly(12, 0), 300, Rotation.Sequence).Value;
        var slide = plan.AddSlide(block.Id, Layout.Full, [new SlideViewDefinition(ViewPosition.Full, _app.Views[0].Id, null)]).Value;
        _slideViewId = slide.Views[0].Id;
        await Database.PersistAsync(_app, device);
        await Database.PersistAsync(schedule, plan);
    }

    [Test]
    [DisplayName("given an installed app when looking up its view then the app and view name are returned")]
    public async Task GivenAnInstalledAppWhenLookingUpItsViewThenTheAppAndViewNameAreReturned()
    {
        await using var context = Database.CreateContext();

        var labels = await new EfRenderLabels(context).FindViewLabelsAsync([_app.Views[0].Id, ViewId.New()], CancellationToken.None);

        await Assert.That(labels.Count).IsEqualTo(1);
        await Assert.That(labels[_app.Views[0].Id]).IsEqualTo(new RenderViewLabel("Weather", "Today"));
    }

    [Test]
    [DisplayName("given a planned view when looking up its placement then the day plan and block times are returned")]
    public async Task GivenAPlannedViewWhenLookingUpItsPlacementThenTheDayPlanAndBlockTimesAreReturned()
    {
        await using var context = Database.CreateContext();

        var placement = await new EfRenderLabels(context).FindPlacementAsync(_slideViewId, CancellationToken.None);

        await Assert.That(placement).IsEqualTo(new RenderPlacementLabel("Workday", new TimeOnly(7, 0), new TimeOnly(12, 0)));
    }

    [Test]
    [DisplayName("given an unknown placement when looking it up then nothing is returned")]
    public async Task GivenAnUnknownPlacementWhenLookingItUpThenNothingIsReturned()
    {
        await using var context = Database.CreateContext();

        var placement = await new EfRenderLabels(context).FindPlacementAsync(SlideViewId.New(), CancellationToken.None);

        await Assert.That(placement).IsNull();
    }
}
