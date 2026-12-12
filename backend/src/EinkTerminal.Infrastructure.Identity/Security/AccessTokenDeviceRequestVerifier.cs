using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Infrastructure.Identity.Security;

public sealed class AccessTokenDeviceRequestVerifier : IDeviceRequestVerifier
{
    public Task<Result> VerifyAsync(DeviceRequestProof proof, string secret, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Success());
}
