using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Platform;

namespace EinkTerminal.Application.Features.Platform;

public sealed class DisplayLanguageProvider(SystemSettingsProvider settings) : IDisplayLanguageSource
{
    private string? _language;

    public async Task<string> GetAsync(CancellationToken cancellationToken = default)
    {
        if (_language is null)
        {
            var current = await settings.GetAsync(cancellationToken);
            _language = DisplayLanguages.OrDefault(current?.DisplayLanguage);
        }

        return _language;
    }
}
