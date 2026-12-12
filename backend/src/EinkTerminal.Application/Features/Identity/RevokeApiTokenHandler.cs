using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class RevokeApiTokenHandler(DatabaseContext context)
{
    public async Task<Result> ExecuteAsync(ApiTokenId id, CancellationToken cancellationToken)
    {
        var token = await context.ApiTokens.FirstOrDefaultAsync(candidate => candidate.Id == id, cancellationToken);
        if (token is null)
        {
            return IdentityErrors.ApiTokenNotFound;
        }

        context.ApiTokens.Remove(token);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
