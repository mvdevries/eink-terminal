using System.Net;
using EinkTerminal.Api.IntegrationTests.Fixtures;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

[ClassDataSource<EinkTerminalApi>(Shared = SharedType.PerClass)]
public sealed class SystemViewEndpointTests(EinkTerminalApi api)
{
    [Test]
    [DisplayName("given a system view route when requesting then html built from the parameters is returned")]
    [Arguments("/internal/render/system/pending?lang=nl", ">Nog niet gekoppeld<")]
    [Arguments("/internal/render/system/pending", ">Not paired yet<")]
    [Arguments("/internal/render/system/pending?lang=xx", ">Not paired yet<")]
    [Arguments("/internal/render/system/error?reason=timeout", ">timeout<")]
    [Arguments("/internal/render/system/sleeping?from=23:02&until=07:00&now=23:02&night=true&next=Agenda&lang=nl", ">daarna: Agenda · laatst bijgewerkt 23:02<")]
    [Arguments("/internal/render/system/sleeping?from=99&until=x&now=&night=maybe&next=&lang=nl", ">slaapt<")]
    [Arguments("/internal/render/system/nothing-scheduled?apps=1&lang=nl", ">Er staat 1 app klaar,<")]
    [Arguments("/internal/render/system/nothing-scheduled?apps=1&lang=en", ">1 app is ready,<")]
    [Arguments("/internal/render/system/nothing-scheduled?apps=99999999999999999999&lang=nl", ">Er is nog geen app geïnstalleerd.<")]
    public async Task GivenASystemViewRouteWhenRequestingThenHtmlBuiltFromTheParametersIsReturned(string url, string expectedText)
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync(url);
        var html = await response.Content.ReadAsStringAsync();

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
        await Assert.That(response.Content.Headers.ContentType?.MediaType).IsEqualTo("text/html");
        await Assert.That(html.Contains(expectedText, StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given an unknown or removed view name when requesting then not found is returned")]
    [Arguments("/internal/render/system/idle")]
    [Arguments("/internal/render/system/unknown")]
    public async Task GivenAnUnknownOrRemovedViewNameWhenRequestingThenNotFoundIsReturned(string url)
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync(url);

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.NotFound);
    }

    [Test]
    [DisplayName("given a reason with markup when requesting error then it is escaped")]
    public async Task GivenAReasonWithMarkupWhenRequestingErrorThenItIsEscaped()
    {
        using var client = api.CreateClient();

        var html = await client.GetStringAsync("/internal/render/system/error?reason=%3Cscript%3Ealert(1)%3C/script%3E");

        await Assert.That(html.Contains("<script>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("&lt;script&gt;", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given the system font when requesting it then the file is served")]
    public async Task GivenTheSystemFontWhenRequestingItThenTheFileIsServed()
    {
        using var client = api.CreateClient();

        using var response = await client.GetAsync("/system-fonts/InterVariable.woff2");

        await Assert.That(response.StatusCode).IsEqualTo(HttpStatusCode.OK);
    }
}
