using EinkTerminal.Application.Ports;
using Microsoft.AspNetCore.DataProtection;

namespace EinkTerminal.Infrastructure.Identity.Security;

public sealed class DataProtectionSecretProtector : ISecretProtector
{
    private const string Purpose = "EinkTerminal.Secrets.v1";

    private readonly IDataProtector _protector;

    public DataProtectionSecretProtector(IDataProtectionProvider provider) =>
        _protector = provider.CreateProtector(Purpose);

    public string Protect(string plaintext) => _protector.Protect(plaintext);

    public string Unprotect(string protectedValue) => _protector.Unprotect(protectedValue);
}
