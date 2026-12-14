using EinkTerminal.Domain.Common;

namespace EinkTerminal.Domain.Identity;

public sealed class User : AggregateRoot<UserId>
{
    private User()
    {
    }

    public string Username { get; private set; } = string.Empty;

    public const int NameMaxLength = 100;

    public string PasswordHash { get; private set; } = string.Empty;

    public string Name { get; private set; } = string.Empty;

    public static User Create(string username, string name, string passwordHash) => new()
    {
        Id = UserId.New(),
        Username = username,
        Name = name,
        PasswordHash = passwordHash,
    };

    public void ChangePassword(string passwordHash) => PasswordHash = passwordHash;

    public void Rename(string name) => Name = name;
}
