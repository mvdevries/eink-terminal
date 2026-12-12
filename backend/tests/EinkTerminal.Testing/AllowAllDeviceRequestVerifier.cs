using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Testing;

public sealed class AllowAllDeviceRequestVerifier : IDeviceRequestVerifier
{
    public List<DeviceRequestProof> Proofs { get; } = [];

    public Task<Result> VerifyAsync(DeviceRequestProof proof, string secret, CancellationToken cancellationToken)
    {
        Proofs.Add(proof);
        return Task.FromResult(Result.Success());
    }
}
