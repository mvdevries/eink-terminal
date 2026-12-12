namespace EinkTerminal.Application.Features.Apps;

public interface IAppPackageService
{
    Task<AppStageResult> StageAsync(Stream package, CancellationToken cancellationToken);

    Task DeleteAsync(string slug, CancellationToken cancellationToken);
}
