using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class CreateOwnerHandler(DatabaseContext context, IPasswordHasher passwordHasher)
{
    public async Task<Result<User>> ExecuteAsync(string username, string? name, string password, CancellationToken cancellationToken)
    {
        var trimmedUsername = username?.Trim() ?? string.Empty;
        if (trimmedUsername.Length == 0)
        {
            return IdentityErrors.UsernameRequired;
        }

        var normalizedName = UserName.Normalize(string.IsNullOrWhiteSpace(name) ? trimmedUsername : name);
        if (normalizedName.IsFailure)
        {
            return normalizedName.Error;
        }

        if (!PasswordPolicy.IsAcceptable(password))
        {
            return IdentityErrors.PasswordTooShort;
        }

        if (await context.Users.AnyAsync(cancellationToken))
        {
            return IdentityErrors.SetupAlreadyCompleted;
        }

        var user = User.Create(trimmedUsername, normalizedName.Value, passwordHasher.Hash(password));
        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

        return user;
    }
}
