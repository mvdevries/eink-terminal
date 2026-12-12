namespace EinkTerminal.Application.Features.Devices;

public sealed record DeviceRequest(string Method, string Path, ReadOnlyMemory<byte> Body, DeviceHeaders Headers);
