using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Devices;

public sealed class DeviceAuthenticator(
    DatabaseContext database,
    ISecretProtector secretProtector,
    IDeviceRequestVerifier verifier)
{
    public async Task<Result<Device>> AuthenticateAsync(DeviceRequest request, CancellationToken cancellationToken)
    {
        var mac = Device.NormalizeMacAddress(request.Headers.MacAddress);
        if (mac.IsFailure)
        {
            return DeviceErrors.Unauthorized;
        }

        var device = await database.Devices.FirstOrDefaultAsync(candidate => candidate.MacAddress == mac.Value, cancellationToken);
        if (device is null)
        {
            return DeviceErrors.Unauthorized;
        }

        var secret = secretProtector.Unprotect(device.Pairing.AccessToken);
        if (!DeviceCredentials.TokensMatch(secret, request.Headers.AccessToken))
        {
            return DeviceErrors.Unauthorized;
        }

        var verified = await verifier.VerifyAsync(ToProof(request), secret, cancellationToken);
        return verified.IsSuccess ? device : DeviceErrors.Unauthorized;
    }

    private static DeviceRequestProof ToProof(DeviceRequest request) => new(
        request.Method,
        request.Path,
        request.Body,
        request.Headers.Timestamp,
        request.Headers.Nonce,
        request.Headers.Signature);
}
