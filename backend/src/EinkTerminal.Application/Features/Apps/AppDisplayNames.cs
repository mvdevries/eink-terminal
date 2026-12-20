using EinkTerminal.Domain.Apps;

namespace EinkTerminal.Application.Features.Apps;

public static class AppDisplayNames
{
    public static void Apply(App app, string language)
    {
        var manifest = app.Manifest.RootElement;
        app.ApplyDisplayNames(
            AppManifestTranslations.Name(manifest, language),
            AppManifestTranslations.ViewNames(manifest, language));
    }
}
