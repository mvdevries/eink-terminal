using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Apps;

public sealed class RevealAppSecretsHandler(DatabaseContext context, ISecretProtector protector)
{
    public async Task<Result<IReadOnlyDictionary<string, string>>> HandleAsync(Guid id, CancellationToken cancellationToken)
    {
        var appId = new AppId(id);

        var app = await context.Apps
            .AsNoTracking()
            .Include(candidate => candidate.Secrets)
            .FirstOrDefaultAsync(candidate => candidate.Id == appId, cancellationToken);

        if (app is null)
        {
            return AppErrors.NotFound(id);
        }

        var secrets = app.Secrets.ToDictionary(secret => secret.Key, secret => protector.Unprotect(secret.ProtectedValue));
        return Result<IReadOnlyDictionary<string, string>>.Success(AppSecretValues.ForSchema(secrets, AppManifestSchema.ReadSecrets(app.Manifest.RootElement)));
    }
}
