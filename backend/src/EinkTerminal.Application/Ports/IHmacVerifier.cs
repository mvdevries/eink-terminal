using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Ports;

public sealed record SignedRequest(
    string Method,
    string Path,
    string Body,
    string Timestamp,
    string Nonce,
    string Signature);

public interface IHmacVerifier
{
    Result Verify(SignedRequest request, string secret);
}
