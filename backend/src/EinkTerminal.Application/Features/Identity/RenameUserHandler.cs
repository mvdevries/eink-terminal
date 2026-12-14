using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class RenameUserHandler(DatabaseContext context)
{
    public async Task<Result<User>> ExecuteAsync(UserId userId, string? name, CancellationToken cancellationToken)
    {
        var normalized = UserName.Normalize(name);
        if (normalized.IsFailure)
        {
            return normalized.Error;
        }

        var user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return IdentityErrors.InvalidCredentials;
        }

        user.Rename(normalized.Value);
        await context.SaveChangesAsync(cancellationToken);
        return user;
    }
}
