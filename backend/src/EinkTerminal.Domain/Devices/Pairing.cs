namespace EinkTerminal.Domain.Devices;

public sealed record Pairing(string AccessToken, string FriendlyId, PairingStatus Status);
