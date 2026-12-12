using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Identity;
using EinkTerminal.Application.Ports;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class AuthenticateHandler(DatabaseContext context, IPasswordHasher passwordHasher)
{
    private const string DummyHash = "pbkdf2-sha256$210000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=";

    public async Task<Result<User>> ExecuteAsync(string username, string password, CancellationToken cancellationToken)
    {
        var user = await context.Users.FirstOrDefaultAsync(candidate => candidate.Username == username, cancellationToken);
        if (user is null)
        {
            passwordHasher.Verify(password ?? string.Empty, DummyHash);
            return IdentityErrors.InvalidCredentials;
        }

        if (!passwordHasher.Verify(password ?? string.Empty, user.PasswordHash))
        {
            return IdentityErrors.InvalidCredentials;
        }

        return user;
    }
}
