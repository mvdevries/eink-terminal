using System.Text.Json;
using EinkTerminal.Apps.UnitTests.Support;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Apps.Options;
using EinkTerminal.Infrastructure.Apps.Scripting;
using Microsoft.Extensions.Options;

namespace EinkTerminal.Apps.UnitTests;

public sealed class RepositoryMiniAppDataScriptsTests
{
    private const string NotSetUpMarker = "{\"notSetUp\":true}";
    private const string CommuteSettings = """{"origin":"52.1,4.1","destination":"52.2,4.2"}""";
    private const string CommuteSecrets = """{"apiKey":"test-key"}""";
    private const string AdventOfCodeSettings = """{"leaderboardId":"1001","memberId":"1"}""";
    private const string AdventOfCodeSecrets = """{"session":"test-session"}""";

    private static readonly string[] AllowedHosts = ["api.tomtom.com", "adventofcode.com", "calendar.google.com"];

    [Test]
    [DisplayName("given commute without a required value when its data script runs then it returns the not set up marker without an http call")]
    [Arguments("{}", "{}")]
    [Arguments(CommuteSettings, "{}")]
    [Arguments(CommuteSettings, """{"apiKey":"  "}""")]
    [Arguments("""{"destination":"52.2,4.2"}""", CommuteSecrets)]
    [Arguments("""{"origin":"52.1,4.1","destination":" "}""", CommuteSecrets)]
    public async Task GivenCommuteWithoutARequiredValueWhenItsDataScriptRunsThenItReturnsTheNotSetUpMarkerWithoutAnHttpCall(
        string settings,
        string secrets) =>
        await AssertNotSetUpWithoutHttpCallAsync("commute", settings, secrets);

    [Test]
    [DisplayName("given adventofcode without a required value when its data script runs then it returns the not set up marker without an http call")]
    [Arguments("{}", "{}")]
    [Arguments(AdventOfCodeSettings, "{}")]
    [Arguments(AdventOfCodeSettings, """{"session":"  "}""")]
    [Arguments("""{"memberId":"1"}""", AdventOfCodeSecrets)]
    [Arguments("""{"leaderboardId":" ","memberId":"1"}""", AdventOfCodeSecrets)]
    public async Task GivenAdventofcodeWithoutARequiredValueWhenItsDataScriptRunsThenItReturnsTheNotSetUpMarkerWithoutAnHttpCall(
        string settings,
        string secrets) =>
        await AssertNotSetUpWithoutHttpCallAsync("adventofcode", settings, secrets);

    [Test]
    [DisplayName("given agenda without a calendar link when its data script runs then it returns the not set up marker without an http call")]
    [Arguments("{}")]
    [Arguments("""{"calendars":null}""")]
    [Arguments("""{"calendars":{}}""")]
    [Arguments("""{"calendars":{"Home":""}}""")]
    [Arguments("""{"calendars":{"Home":"  ","Work":null}}""")]
    public async Task GivenAgendaWithoutACalendarLinkWhenItsDataScriptRunsThenItReturnsTheNotSetUpMarkerWithoutAnHttpCall(
        string secrets) =>
        await AssertNotSetUpWithoutHttpCallAsync("agenda", "{}", secrets);

    [Test]
    [DisplayName("given one filled calendar link when the agenda data script runs then it fetches that calendar and keeps the link out of the data")]
    [Arguments("""{"calendars":{"Home":"https://calendar.google.com/test.ics"}}""")]
    [Arguments("""{"calendars":{"Home":"webcal://calendar.google.com/test.ics","Work":""}}""")]
    public async Task GivenOneFilledCalendarLinkWhenTheAgendaDataScriptRunsThenItFetchesThatCalendarAndKeepsTheLinkOutOfTheData(
        string secrets)
    {
        var http = new FakeAppDataHttpClient("BEGIN:VCALENDAR\r\nEND:VCALENDAR\r\n");

        var result = await RunAsync("agenda", "{}", secrets, http);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(http.Requests.Count).IsEqualTo(1);
        await Assert.That(http.Requests[0]).IsEqualTo(new Uri("https://calendar.google.com/test.ics"));
        await Assert.That(result.Value.RootElement.GetProperty("columns").GetArrayLength()).IsEqualTo(7);
        await Assert.That(result.Value.RootElement.GetRawText()).DoesNotContain("calendar.google.com");
    }

    [Test]
    [DisplayName("given one unusable calendar link next to a usable one when the agenda data script runs then it fails")]
    public async Task GivenOneUnusableCalendarLinkNextToAUsableOneWhenTheAgendaDataScriptRunsThenItFails()
    {
        var http = new FakeAppDataHttpClient("BEGIN:VCALENDAR\r\nEND:VCALENDAR\r\n");

        var result = await RunAsync(
            "agenda",
            "{}",
            """{"calendars":{"Home":"https://calendar.google.com/test.ics","Work":"http://calendar.google.com/work.ics"}}""",
            http);

        await Assert.That(result.IsFailure).IsTrue();
    }

    [Test]
    [DisplayName("given a configured mini-app when the response is unusable then its data script fails")]
    [Arguments("commute", CommuteSettings, CommuteSecrets, "{}")]
    [Arguments("commute", CommuteSettings, CommuteSecrets, """{"routes":[{"summary":{"travelTimeInSeconds":600}}]}""")]
    [Arguments("adventofcode", AdventOfCodeSettings, AdventOfCodeSecrets, "{}")]
    [Arguments("adventofcode", AdventOfCodeSettings, AdventOfCodeSecrets, "<html></html>")]
    public async Task GivenAConfiguredMiniAppWhenTheResponseIsUnusableThenItsDataScriptFails(
        string slug,
        string settings,
        string secrets,
        string response)
    {
        var http = new FakeAppDataHttpClient(response);

        var result = await RunAsync(slug, settings, secrets, http);

        await Assert.That(result.IsFailure).IsTrue();
        await Assert.That(http.Requests.Count).IsEqualTo(1);
    }

    [Test]
    [DisplayName("given an incomplete alternative route when the commute data script runs then only the usable route is returned")]
    public async Task GivenAnIncompleteAlternativeRouteWhenTheCommuteDataScriptRunsThenOnlyTheUsableRouteIsReturned()
    {
        var http = new FakeAppDataHttpClient(
            """{"routes":[{"summary":{"travelTimeInSeconds":600,"lengthInMeters":9000}},{"summary":{"travelTimeInSeconds":null,"lengthInMeters":9500}}]}""");

        var result = await RunAsync("commute", CommuteSettings, CommuteSecrets, http);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("total").GetInt32()).IsEqualTo(10);
        await Assert.That(result.Value.RootElement.GetProperty("alternatives").GetArrayLength()).IsEqualTo(0);
    }

    [Test]
    [DisplayName("given an empty leaderboard when the adventofcode data script runs then it returns the leaderboard data")]
    public async Task GivenAnEmptyLeaderboardWhenTheAdventofcodeDataScriptRunsThenItReturnsTheLeaderboardData()
    {
        var http = new FakeAppDataHttpClient("""{"members":{}}""");

        var result = await RunAsync("adventofcode", AdventOfCodeSettings, AdventOfCodeSecrets, http);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetProperty("year").ValueKind).IsEqualTo(JsonValueKind.Number);
        await Assert.That(result.Value.RootElement.GetProperty("tiles").GetArrayLength()).IsEqualTo(12);
        await Assert.That(result.Value.RootElement.GetProperty("board").GetArrayLength()).IsEqualTo(0);
    }

    private static async Task AssertNotSetUpWithoutHttpCallAsync(string slug, string settings, string secrets)
    {
        var http = new FakeAppDataHttpClient("{}");

        var result = await RunAsync(slug, settings, secrets, http);

        await Assert.That(result.IsSuccess).IsTrue();
        await Assert.That(result.Value.RootElement.GetRawText()).IsEqualTo(NotSetUpMarker);
        await Assert.That(http.Requests.Count).IsEqualTo(0);
    }

    private static async Task<Result<JsonDocument>> RunAsync(
        string slug,
        string settings,
        string secrets,
        FakeAppDataHttpClient http)
    {
        var runner = new JintDataScriptRunner(Options.Create(new AppsOptions()), http);

        return await runner.RunAsync(
            await RepositoryMiniApps.ReadDataScriptAsync(slug),
            JsonDocument.Parse(settings),
            JsonDocument.Parse(secrets),
            AllowedHosts,
            CancellationToken.None);
    }
}
