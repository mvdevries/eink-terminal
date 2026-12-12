using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class ChangePasswordHandler(DatabaseContext context, IPasswordHasher passwordHasher)
{
    public async Task<Result> ExecuteAsync(UserId userId, string currentPassword, string newPassword, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Id == userId, cancellationToken);
        if (user is null)
        {
            return IdentityErrors.InvalidCredentials;
        }

        if (!passwordHasher.Verify(currentPassword ?? string.Empty, user.PasswordHash))
        {
            return IdentityErrors.InvalidCredentials;
        }

        if (!PasswordPolicy.IsAcceptable(newPassword))
        {
            return IdentityErrors.PasswordTooShort;
        }

        user.ChangePassword(passwordHasher.Hash(newPassword));
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
