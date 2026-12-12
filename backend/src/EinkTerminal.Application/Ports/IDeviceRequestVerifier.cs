using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Ports;

public sealed record DeviceRequestProof(
    string Method,
    string Path,
    ReadOnlyMemory<byte> Body,
    string? Timestamp,
    string? Nonce,
    string? Signature);

public interface IDeviceRequestVerifier
{
    Task<Result> VerifyAsync(DeviceRequestProof proof, string secret, CancellationToken cancellationToken);
}
