using System.Globalization;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Api.Endpoints.Internal;

public sealed record SystemViewTexts(
    string HtmlLanguage,
    string PendingTitle,
    string PendingHeading,
    string PendingBody,
    string PendingOpen,
    string PendingChoose,
    string ErrorTitle,
    IReadOnlyList<string> ErrorHeading,
    string ErrorDefaultReason,
    IReadOnlyList<string> ErrorSteps,
    string ErrorFooter,
    string SleepingTitle,
    string Sleeping,
    string SleepingUntil,
    string LastUpdated,
    string Next,
    string NothingScheduledTitle,
    string NoAppInstalled,
    IReadOnlyList<string> NoAppSteps,
    string NoAppFooter,
    string OneAppReady,
    string AppsReady,
    string NoBlockInPlanning,
    IReadOnlyList<string> PlanningSteps,
    string PlanningFooter)
{
    public static readonly SystemViewTexts English = new(
        "en",
        "Not paired",
        "Not paired yet",
        "Pair this screen in the management UI.",
        "Open {0}",
        "Choose Pair new device",
        "Error",
        ["Screen could not", "be created"],
        "Something went wrong while creating this screen.",
        ["Check the render history", "Check the app settings"],
        "Management › Renders",
        "Sleep screen",
        "sleeping",
        "sleeping until {0}",
        "last updated {0}",
        "next: {0}",
        "Nothing scheduled",
        "No app has been installed yet.",
        ["Install an app", "Add it to the planning"],
        "Management › Apps",
        "1 app is ready,",
        "{0} apps are ready,",
        "but there is no block in the planning.",
        ["Open the planning", "Choose an app and a time"],
        "Management › Planning");

    public static readonly SystemViewTexts Dutch = new(
        "nl",
        "Niet gekoppeld",
        "Nog niet gekoppeld",
        "Koppel dit scherm in beheer.",
        "Open {0}",
        "Kies Nieuw apparaat koppelen",
        "Fout",
        ["Scherm kon niet", "worden gemaakt"],
        "Er ging iets mis bij het maken van dit scherm.",
        ["Bekijk de renderhistorie", "Controleer de app-instellingen"],
        "Beheer › Renders",
        "Slaapscherm",
        "slaapt",
        "slaapt tot {0}",
        "laatst bijgewerkt {0}",
        "daarna: {0}",
        "Niets ingepland",
        "Er is nog geen app geïnstalleerd.",
        ["Installeer een app", "Zet hem in de planning"],
        "Beheer › Apps",
        "Er staat 1 app klaar,",
        "Er staan {0} apps klaar,",
        "maar geen enkel blok in de planning.",
        ["Open de planning", "Kies een app en een tijd"],
        "Beheer › Planning");

    public static SystemViewTexts For(string? language) =>
        DisplayLanguages.OrDefault(language) == DisplayLanguages.Dutch ? Dutch : English;

    public static string Format(string template, object value) =>
        string.Format(CultureInfo.InvariantCulture, template, value);
}
