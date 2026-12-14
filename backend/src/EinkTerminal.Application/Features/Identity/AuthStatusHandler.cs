using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class AuthStatusHandler(DatabaseContext context)
{
    public async Task<bool> SetupRequiredAsync(CancellationToken cancellationToken) =>
        !await context.Users.AnyAsync(cancellationToken);

    public Task<string?> NameOfAsync(UserId userId, CancellationToken cancellationToken) =>
        context.Users
            .Where(user => user.Id == userId)
            .Select(user => (string?)user.Name)
            .FirstOrDefaultAsync(cancellationToken);
}
