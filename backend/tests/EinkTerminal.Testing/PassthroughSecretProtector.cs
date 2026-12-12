using EinkTerminal.Application.Ports;

namespace EinkTerminal.Testing;

public sealed class PassthroughSecretProtector : ISecretProtector
{
    public string Protect(string plaintext) => $"protected:{plaintext}";

    public string Unprotect(string protectedValue) => protectedValue["protected:".Length..];
}
