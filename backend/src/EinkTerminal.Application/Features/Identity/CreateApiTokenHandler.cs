using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;

namespace EinkTerminal.Application.Features.Identity;

public sealed record CreatedApiToken(ApiToken Token, string Secret);

public sealed class CreateApiTokenHandler(DatabaseContext context, ISecretProtector secretProtector)
{
    public async Task<Result<CreatedApiToken>> ExecuteAsync(string name, CancellationToken cancellationToken)
    {
        var trimmedName = name?.Trim() ?? string.Empty;
        if (trimmedName.Length == 0)
        {
            return IdentityErrors.ApiTokenNameRequired;
        }

        var credential = ApiCredentialFactory.Create();
        var token = ApiToken.Create(trimmedName, credential.KeyId, secretProtector.Protect(credential.Secret));
        context.ApiTokens.Add(token);
        await context.SaveChangesAsync(cancellationToken);

        return new CreatedApiToken(token, credential.Secret);
    }
}
