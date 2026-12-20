using System.Text.Json;
using EinkTerminal.Application.Features.Platform;
using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class AppDataService(
    DatabaseContext context,
    IAppPackageStore packageStore,
    IDataScriptRunner scriptRunner,
    ISecretProtector protector,
    IDisplayLanguageSource displayLanguage,
    TimeProvider timeProvider)
{
    public async Task<Result<JsonDocument>> GetDataAsync(Guid appId, CancellationToken cancellationToken)
    {
        var id = new AppId(appId);

        var app = await context.Apps
            .Include(candidate => candidate.Secrets)
            .FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(appId);
        }

        var manifest = app.Manifest.RootElement;
        var dataEntry = AppManifestSchema.ReadDataEntry(manifest);

        if (dataEntry is null)
        {
            return JsonDocument.Parse("{}");
        }

        var schema = AppManifestSchema.ReadSettings(manifest);
        var effectiveSettings = AppSettingsJson.Effective(app.Settings?.RootElement, schema, await displayLanguage.GetAsync(cancellationToken));
        var settingsHash = AppSettingsJson.Hash(effectiveSettings);
        var ttlSeconds = AppManifestSchema.ReadDataTtl(manifest) ?? 0;
        var now = timeProvider.GetUtcNow();

        var cache = await context.AppDataCaches
            .FirstOrDefaultAsync(entry => entry.AppId == id && entry.SettingsHash == settingsHash, cancellationToken);

        if (cache is not null && cache.IsFresh(now, ttlSeconds))
        {
            return cache.Data;
        }

        var allowedHosts = AppDataHosts.Combine(
            AppManifestSchema.ReadDataAllowedHosts(manifest),
            AppManifestSchema.ReadDataAllowedHostSettings(manifest),
            effectiveSettings);
        var scriptResult = await RunScriptAsync(app, dataEntry, allowedHosts, effectiveSettings, cancellationToken);

        if (scriptResult.IsFailure)
        {
            return scriptResult.Error;
        }

        await StoreAsync(id, settingsHash, scriptResult.Value, now, cache, cancellationToken);

        return scriptResult.Value;
    }

    public async Task<JsonDocument?> GetCachedDataAsync(Guid appId, CancellationToken cancellationToken)
    {
        var id = new AppId(appId);
        var cache = await context.AppDataCaches
            .AsNoTracking()
            .Where(entry => entry.AppId == id)
            .OrderByDescending(entry => entry.FetchedAt)
            .FirstOrDefaultAsync(cancellationToken);
        return cache?.Data;
    }

    private async Task<Result<JsonDocument>> RunScriptAsync(
        App app,
        string dataEntry,
        IReadOnlyList<string> allowedHosts,
        JsonDocument effectiveSettings,
        CancellationToken cancellationToken)
    {
        var script = await packageStore.ReadTextAsync(app.Slug, dataEntry, cancellationToken);

        if (script is null)
        {
            return AppErrors.FileMissing(dataEntry);
        }

        var secretSchema = AppManifestSchema.ReadSecrets(app.Manifest.RootElement);
        var secrets = AppSecretValues.ForScript(
            app.Secrets.ToDictionary(secret => secret.Key, secret => protector.Unprotect(secret.ProtectedValue)),
            secretSchema);

        return await scriptRunner.RunAsync(script, effectiveSettings, secrets, allowedHosts, cancellationToken);
    }

    private async Task StoreAsync(
        AppId appId,
        string settingsHash,
        JsonDocument data,
        DateTimeOffset now,
        AppDataCache? cache,
        CancellationToken cancellationToken)
    {
        if (cache is null)
        {
            context.AppDataCaches.Add(AppDataCache.Create(appId, settingsHash, data, now));
        }
        else
        {
            cache.Update(data, now);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
