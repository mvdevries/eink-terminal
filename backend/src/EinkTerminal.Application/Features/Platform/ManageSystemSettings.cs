using EinkTerminal.Application.Features.Apps;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Platform;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Platform;

public sealed record SystemSettingsUpdate(
    int RefreshMinSeconds,
    int RefreshMaxSeconds,
    int RetentionHours,
    ViewId? SleepScreenViewId,
    ViewId? NothingScheduledScreenViewId,
    string DisplayLanguage);

public sealed class ManageSystemSettings(DatabaseContext database)
{
    public static readonly Error ViewNotFound =
        Error.Invalid("system_settings.view_not_found", "The chosen view does not exist.");

    public async Task<SystemSettings> GetAsync(CancellationToken cancellationToken)
    {
        var settings = await database.SystemSettings.AsNoTracking().FirstOrDefaultAsync(cancellationToken);
        return settings ?? SystemSettings.CreateDefault();
    }

    public async Task<Result<SystemSettings>> UpdateAsync(SystemSettingsUpdate update, CancellationToken cancellationToken)
    {
        if (!await ChosenViewsExistAsync(update, cancellationToken))
        {
            return ViewNotFound;
        }

        var settings = await database.SystemSettings.FirstOrDefaultAsync(cancellationToken);
        if (settings is null)
        {
            settings = SystemSettings.CreateDefault();
            database.SystemSettings.Add(settings);
        }

        var previousLanguage = settings.DisplayLanguage;
        var result = settings.Update(
            update.RefreshMinSeconds,
            update.RefreshMaxSeconds,
            update.RetentionHours,
            update.SleepScreenViewId,
            update.NothingScheduledScreenViewId,
            update.DisplayLanguage);
        if (result.IsFailure)
        {
            return result.Error;
        }

        if (previousLanguage != settings.DisplayLanguage)
        {
            await ApplyAppDisplayNamesAsync(settings.DisplayLanguage, cancellationToken);
        }

        await database.SaveChangesAsync(cancellationToken);
        return settings;
    }

    private async Task ApplyAppDisplayNamesAsync(string language, CancellationToken cancellationToken)
    {
        var apps = await database.Apps.Include(app => app.Views).ToListAsync(cancellationToken);
        foreach (var app in apps)
        {
            AppDisplayNames.Apply(app, language);
        }
    }

    private async Task<bool> ChosenViewsExistAsync(SystemSettingsUpdate update, CancellationToken cancellationToken)
    {
        var chosen = new[] { update.SleepScreenViewId, update.NothingScheduledScreenViewId }
            .OfType<ViewId>()
            .Distinct()
            .ToList();
        if (chosen.Count == 0)
        {
            return true;
        }

        var existing = await database.Apps.AsNoTracking()
            .SelectMany(app => app.Views)
            .Select(view => view.Id)
            .ToListAsync(cancellationToken);

        return chosen.All(existing.Contains);
    }
}
