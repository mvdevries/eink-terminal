using EinkTerminal.Domain.Identity;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Identity;

public sealed class ListApiTokensHandler(DatabaseContext context)
{
    public async Task<IReadOnlyList<ApiToken>> ExecuteAsync(CancellationToken cancellationToken) =>
        await context.ApiTokens
            .OrderBy(token => token.CreatedAt)
            .ToListAsync(cancellationToken);
}
