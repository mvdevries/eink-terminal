using System.Text.Json;
using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.UnitTests.Apps;

public sealed class AppMapperTests
{
    [Test]
    [DisplayName("given an app with a view preview when mapping the detail then the view carries its preview")]
    public async Task GivenAnAppWithAViewPreviewWhenMappingTheDetailThenTheViewCarriesItsPreview()
    {
        var manifest = JsonDocument.Parse("""{ "views": [ { "key": "full", "preview": "previews/full.png" } ] }""");
        var app = App.CreateOk("clock", "Clock", "1.0.0", "/apps/clock", manifest, new AppSource(SourceType.Zip, "clock.zip", DateTimeOffset.UnixEpoch));
        app.ReplaceViews([View.Create("full", "Full", Template.Full, "views/full.html")]);

        var detail = AppMapper.ToDetail(app, [], "en");

        await Assert.That(detail.Views[0].Preview).IsEqualTo("previews/full.png");
    }
}
