using EinkTerminal.Application.Ports;
using System.Text.Json;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class UpdateAppSettingsHandler(DatabaseContext context, IDisplayLanguageSource displayLanguage)
{
    public async Task<Result<AppDetail>> HandleAsync(Guid id, JsonElement settings, CancellationToken cancellationToken)
    {
        var appId = new AppId(id);

        var app = await context.Apps
            .Include(candidate => candidate.Views)
            .Include(candidate => candidate.Secrets)
            .FirstOrDefaultAsync(candidate => candidate.Id == appId, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(id);
        }

        var schema = AppManifestSchema.ReadSettings(app.Manifest.RootElement);
        var validation = AppSettingsValidator.Validate(settings, schema);

        if (validation.IsFailure)
        {
            return validation.Error;
        }

        app.SetSettings(JsonDocument.Parse(settings.GetRawText()));
        await context.SaveChangesAsync(cancellationToken);

        return await AppDetailBuilder.BuildAsync(app, context, await displayLanguage.GetAsync(cancellationToken), cancellationToken);
    }
}
