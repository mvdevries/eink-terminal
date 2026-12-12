using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Identity;

public sealed class User : AggregateRoot<UserId>
{
    private User()
    {
    }

    public string Username { get; private set; } = string.Empty;

    public string PasswordHash { get; private set; } = string.Empty;

    public static User Create(string username, string passwordHash) => new()
    {
        Id = UserId.New(),
        Username = username,
        PasswordHash = passwordHash,
    };

    public void ChangePassword(string passwordHash) => PasswordHash = passwordHash;
}
