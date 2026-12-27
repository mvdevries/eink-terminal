using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class UpdateAppSecretsHandler(DatabaseContext context, ISecretProtector protector)
{
    public async Task<Result> HandleAsync(
        Guid id,
        IReadOnlyDictionary<string, string?> secrets,
        CancellationToken cancellationToken)
    {
        var appId = new AppId(id);

        var app = await context.Apps
            .Include(candidate => candidate.Secrets)
            .FirstOrDefaultAsync(candidate => candidate.Id == appId, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(id);
        }

        var schema = AppManifestSchema.ReadSecrets(app.Manifest.RootElement)
            .ToDictionary(field => field.Key);

        foreach (var (key, value) in secrets)
        {
            if (!schema.TryGetValue(key, out var field))
            {
                return AppErrors.SecretNotInSchema(key);
            }

            if (!string.IsNullOrEmpty(value) && AppDictionary.IsDictionaryField(field) && !AppDictionary.IsValidText(value))
            {
                return AppErrors.SecretNotADictionary(key);
            }
        }

        foreach (var (key, value) in secrets)
        {
            if (string.IsNullOrEmpty(value))
            {
                app.RemoveSecret(key);
            }
            else
            {
                app.SetSecret(key, protector.Protect(value));
            }
        }

        await RemoveCachedDataAsync(appId, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task RemoveCachedDataAsync(AppId appId, CancellationToken cancellationToken)
    {
        var cachedData = await context.AppDataCaches
            .Where(cache => cache.AppId == appId)
            .ToListAsync(cancellationToken);

        context.AppDataCaches.RemoveRange(cachedData);
    }
}
