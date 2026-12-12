using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class AuthStatusHandler(DatabaseContext context)
{
    public async Task<bool> SetupRequiredAsync(CancellationToken cancellationToken) =>
        !await context.Users.AnyAsync(cancellationToken);
}
