using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Identity;

public sealed class User : AggregateRoot<UserId>
{
    private User()
    {
    }

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;
}
