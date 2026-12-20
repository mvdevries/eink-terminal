using EinkTerminal.Api.Endpoints.Internal;

namespace EinkTerminal.Api.IntegrationTests.SystemViews;

public sealed class SystemViewRendererTests
{
    [Test]
    [DisplayName("given a base url when rendering pending then the title and pairing link are shown")]
    public async Task GivenABaseUrlWhenRenderingPendingThenTheTitleAndPairingLinkAreShown()
    {
        var html = SystemViewRenderer.Pending("https://eink.test", SystemViewTexts.Dutch);

        await Assert.That(html.StartsWith("<!DOCTYPE html>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Nog niet gekoppeld<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Open eink.test<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">https://eink.test/devices<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a base url with trailing slash when rendering pending then the link has one slash")]
    public async Task GivenABaseUrlWithTrailingSlashWhenRenderingPendingThenTheLinkHasOneSlash()
    {
        var html = SystemViewRenderer.Pending("https://eink.test/", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">https://eink.test/devices<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given markup in the base url when rendering pending then it is escaped")]
    public async Task GivenMarkupInTheBaseUrlWhenRenderingPendingThenItIsEscaped()
    {
        var html = SystemViewRenderer.Pending("https://eink.test/<script>", SystemViewTexts.Dutch);

        await Assert.That(html.Contains("<script>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("&lt;script&gt;", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a host with port when rendering pending then the step shows only host and port")]
    public async Task GivenAHostWithPortWhenRenderingPendingThenTheStepShowsOnlyHostAndPort()
    {
        var html = SystemViewRenderer.Pending("http://localhost:4304", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Open localhost:4304<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">http://localhost:4304/devices<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a very long host when rendering pending then the step is cut on one line with an ellipsis")]
    public async Task GivenAVeryLongHostWhenRenderingPendingThenTheStepIsCutOnOneLineWithAnEllipsis()
    {
        var html = SystemViewRenderer.Pending("https://my-very-long-subdomain.home.example.internal:4304", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Open my-very-long-subdom…<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Kies Nieuw apparaat koppelen<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given no base url when rendering pending then the screen still renders")]
    public async Task GivenNoBaseUrlWhenRenderingPendingThenTheScreenStillRenders()
    {
        var html = SystemViewRenderer.Pending(null, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Nog niet gekoppeld<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a reason when rendering error then title and reason are shown")]
    public async Task GivenAReasonWhenRenderingErrorThenTitleAndReasonAreShown()
    {
        var html = SystemViewRenderer.Error("App Weer: databron time-out", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Scherm kon niet<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">worden gemaakt<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">App Weer: databron time-out<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Beheer › Renders<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a long reason when rendering error then it is cut to two lines with an ellipsis")]
    public async Task GivenALongReasonWhenRenderingErrorThenItIsCutToTwoLinesWithAnEllipsis()
    {
        var reason = "App Weer: databron gaf geen antwoord binnen 10 seconden en de poging is afgebroken na drie nieuwe pogingen zonder resultaat";

        var html = SystemViewRenderer.Error(reason, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">App Weer: databron gaf geen<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("…</text>", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("zonder resultaat", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    [DisplayName("given markup in the reason when rendering error then it is escaped")]
    public async Task GivenMarkupInTheReasonWhenRenderingErrorThenItIsEscaped()
    {
        var html = SystemViewRenderer.Error("<script>alert(1)</script>", SystemViewTexts.Dutch);

        await Assert.That(html.Contains("<script>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("&lt;script&gt;", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given an empty reason when rendering error then a general text is shown")]
    public async Task GivenAnEmptyReasonWhenRenderingErrorThenAGeneralTextIsShown()
    {
        var html = SystemViewRenderer.Error("  ", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Er ging iets mis bij het maken van<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">dit scherm.<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a sleeping window when rendering sleeping then the texts are shown")]
    public async Task GivenASleepingWindowWhenRenderingSleepingThenTheTextsAreShown()
    {
        var html = SystemViewRenderer.Sleeping("14:02", "14:17", "14:02", "false", null, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">slaapt tot 14:17<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">laatst bijgewerkt 14:02<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">14:02<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">14:17<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given a day sleep when rendering sleeping then the night sky is only added for night")]
    public async Task GivenADaySleepWhenRenderingSleepingThenTheNightSkyIsOnlyAddedForNight()
    {
        var day = SystemViewRenderer.Sleeping("14:02", "14:17", "14:02", "false", null, SystemViewTexts.Dutch);
        var night = SystemViewRenderer.Sleeping("23:02", "07:00", "23:02", "true", "Agenda", SystemViewTexts.Dutch);

        await Assert.That(night.Length).IsGreaterThan(day.Length);
    }

    [Test]
    [DisplayName("given night and a next slide when rendering sleeping then the next slide is in the subtext")]
    public async Task GivenNightAndANextSlideWhenRenderingSleepingThenTheNextSlideIsInTheSubtext()
    {
        var html = SystemViewRenderer.Sleeping("23:02", "07:00", "23:02", "true", "Agenda", SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">slaapt tot 07:00<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">daarna: Agenda · laatst bijgewerkt 23:02<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given markup in the next slide when rendering sleeping then it is escaped")]
    public async Task GivenMarkupInTheNextSlideWhenRenderingSleepingThenItIsEscaped()
    {
        var html = SystemViewRenderer.Sleeping("23:02", "07:00", "23:02", "true", "<b>x</b>", SystemViewTexts.Dutch);

        await Assert.That(html.Contains("<b>", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("&lt;b&gt;x&lt;/b&gt;", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given invalid times when rendering sleeping then default texts are shown")]
    public async Task GivenInvalidTimesWhenRenderingSleepingThenDefaultTextsAreShown()
    {
        var html = SystemViewRenderer.Sleeping("25:00", "x", null, "maybe", null, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">slaapt<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("laatst bijgewerkt", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    [DisplayName("given no apps when rendering nothing scheduled then the empty scenario is shown")]
    public async Task GivenNoAppsWhenRenderingNothingScheduledThenTheEmptyScenarioIsShown()
    {
        var html = SystemViewRenderer.NothingScheduled(0, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Niets ingepland<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Er is nog geen app geïnstalleerd.<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Installeer een app<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Beheer › Apps<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given several apps when rendering nothing scheduled then the plural text is shown")]
    public async Task GivenSeveralAppsWhenRenderingNothingScheduledThenThePluralTextIsShown()
    {
        var html = SystemViewRenderer.NothingScheduled(3, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Er staan 3 apps klaar,<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">maar geen enkel blok in de planning.<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Beheer › Planning<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given one app when rendering nothing scheduled then the singular text is shown")]
    public async Task GivenOneAppWhenRenderingNothingScheduledThenTheSingularTextIsShown()
    {
        var html = SystemViewRenderer.NothingScheduled(1, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Er staat 1 app klaar,<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("apps klaar", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    [DisplayName("given a negative app count when rendering nothing scheduled then the empty scenario is shown")]
    public async Task GivenANegativeAppCountWhenRenderingNothingScheduledThenTheEmptyScenarioIsShown()
    {
        var html = SystemViewRenderer.NothingScheduled(-4, SystemViewTexts.Dutch);

        await Assert.That(html.Contains(">Er is nog geen app geïnstalleerd.<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given any system view when rendering then fonts are local and no scripts are included")]
    public async Task GivenAnySystemViewWhenRenderingThenFontsAreLocalAndNoScriptsAreIncluded()
    {
        var html = SystemViewRenderer.NothingScheduled(2, SystemViewTexts.Dutch);

        await Assert.That(html.Contains("/system-fonts/InterVariable.woff2", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains("googleapis", StringComparison.Ordinal)).IsFalse();
        await Assert.That(html.Contains("<script", StringComparison.Ordinal)).IsFalse();
    }

    [Test]
    [DisplayName("given the english texts when rendering pending then the english texts are shown")]
    public async Task GivenTheEnglishTextsWhenRenderingPendingThenTheEnglishTextsAreShown()
    {
        var html = SystemViewRenderer.Pending("https://eink.test", SystemViewTexts.English);

        await Assert.That(html.Contains("<html lang=\"en\">", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Not paired yet<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Pair this screen in the management UI.<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Choose Pair new device<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given the english texts when rendering an error without a reason then the english default reason is shown")]
    public async Task GivenTheEnglishTextsWhenRenderingAnErrorWithoutAReasonThenTheEnglishDefaultReasonIsShown()
    {
        var html = SystemViewRenderer.Error(null, SystemViewTexts.English);

        await Assert.That(html.Contains(">Screen could not<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">be created<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Management › Renders<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given the english texts when rendering sleeping then the english texts are shown")]
    public async Task GivenTheEnglishTextsWhenRenderingSleepingThenTheEnglishTextsAreShown()
    {
        var html = SystemViewRenderer.Sleeping("23:02", "07:00", "23:02", "true", "Agenda", SystemViewTexts.English);

        await Assert.That(html.Contains(">sleeping until 07:00<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">next: Agenda · last updated 23:02<", StringComparison.Ordinal)).IsTrue();
    }

    [Test]
    [DisplayName("given the english texts when rendering nothing scheduled with apps then the english plural text is shown")]
    public async Task GivenTheEnglishTextsWhenRenderingNothingScheduledWithAppsThenTheEnglishPluralTextIsShown()
    {
        var html = SystemViewRenderer.NothingScheduled(3, SystemViewTexts.English);

        await Assert.That(html.Contains(">Nothing scheduled<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">3 apps are ready,<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">but there is no block in the planning.<", StringComparison.Ordinal)).IsTrue();
        await Assert.That(html.Contains(">Management › Planning<", StringComparison.Ordinal)).IsTrue();
    }
}
