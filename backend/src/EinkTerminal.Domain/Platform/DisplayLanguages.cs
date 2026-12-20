namespace EinkTerminal.Domain.Platform;

public static class DisplayLanguages
{
    public const string English = "en";
    public const string Dutch = "nl";
    public const string Default = English;

    public static IReadOnlyList<string> Supported { get; } = [English, Dutch];

    public static bool IsSupported(string? language) =>
        language is not null && Supported.Contains(language, StringComparer.Ordinal);

    public static string OrDefault(string? language) =>
        IsSupported(language) ? language! : Default;
}
