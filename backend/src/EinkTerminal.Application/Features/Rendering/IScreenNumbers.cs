namespace EinkTerminal.Application.Features.Rendering;

public sealed record ScreenNumbers(long Screen, long Version);

public interface IScreenNumbers
{
    Task<ScreenNumbers> ReserveVersionAsync(string screenIdentity, CancellationToken cancellationToken);
}
