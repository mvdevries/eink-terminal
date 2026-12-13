namespace EinkTerminal.DeviceSimulator.Server;

public static class ServerUri
{
    public const string SetupPath = "api/setup";
    public const string DisplayPath = "api/display";
    public const string LogPath = "api/log";

    public static Uri Combine(string serverUrl, string relativePath) =>
        new(new Uri(serverUrl.TrimEnd('/') + "/", UriKind.Absolute), relativePath);

    public static bool IsValidServerUrl(string? serverUrl) =>
        Uri.TryCreate(serverUrl, UriKind.Absolute, out var uri) && IsHttp(uri) && string.IsNullOrEmpty(uri.Query);

    public static Uri? ResolveImage(string serverUrl, string? imageUrl)
    {
        if (string.IsNullOrWhiteSpace(imageUrl))
        {
            return null;
        }

        if (Uri.TryCreate(imageUrl, UriKind.Absolute, out var absolute))
        {
            return IsHttp(absolute) ? absolute : null;
        }

        return Uri.TryCreate(Combine(serverUrl, string.Empty), imageUrl, out var relative) && IsHttp(relative) ? relative : null;
    }

    private static bool IsHttp(Uri uri) => uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
}
