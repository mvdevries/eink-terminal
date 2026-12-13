using EinkTerminal.Application.Features.Devices;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.QuickCycles;

public sealed class ManageQuickCycle(DatabaseContext database)
{
    public async Task<Result<QuickCycleSettings>> GetAsync(Guid deviceId, CancellationToken cancellationToken)
    {
        var id = new DeviceId(deviceId);
        if (!await DeviceExistsAsync(id, cancellationToken))
        {
            return DeviceErrors.NotFound;
        }

        var cycle = await database.QuickCycles.AsNoTracking().FirstOrDefaultAsync(value => value.DeviceId == id, cancellationToken);
        return cycle is null ? QuickCycleSettings.Default : QuickCycleSettings.From(cycle);
    }

    public async Task<Result<QuickCycleSettings>> UpdateAsync(
        Guid deviceId,
        QuickCycleSettings settings,
        CancellationToken cancellationToken)
    {
        var id = new DeviceId(deviceId);
        if (!await DeviceExistsAsync(id, cancellationToken))
        {
            return DeviceErrors.NotFound;
        }

        var viewIds = settings.TypedViewIds();
        var validation = await ValidateAsync(viewIds, settings.TimeoutSeconds, cancellationToken);
        if (validation.IsFailure)
        {
            return validation.Error;
        }

        var cycle = await FindOrCreateAsync(id, cancellationToken);
        var outcome = cycle.Configure(settings.Enabled, viewIds, settings.TimeoutSeconds);
        if (outcome.IsFailure)
        {
            return outcome.Error;
        }

        await database.SaveChangesAsync(cancellationToken);
        return QuickCycleSettings.From(cycle);
    }

    private async Task<Result> ValidateAsync(IReadOnlyList<ViewId> viewIds, int timeoutSeconds, CancellationToken cancellationToken)
    {
        var shape = QuickCycle.Validate(viewIds, timeoutSeconds);
        if (shape.IsFailure)
        {
            return shape;
        }

        return await AllViewsExistAsync(viewIds, cancellationToken)
            ? Result.Success()
            : QuickCycleErrors.ViewNotFound();
    }

    private async Task<bool> AllViewsExistAsync(IReadOnlyList<ViewId> viewIds, CancellationToken cancellationToken)
    {
        if (viewIds.Count == 0)
        {
            return true;
        }

        var found = await database.Set<View>()
            .AsNoTracking()
            .CountAsync(view => viewIds.Contains(view.Id), cancellationToken);
        return found == viewIds.Count;
    }

    private async Task<QuickCycle> FindOrCreateAsync(DeviceId deviceId, CancellationToken cancellationToken)
    {
        var existing = await database.QuickCycles.FirstOrDefaultAsync(value => value.DeviceId == deviceId, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var created = QuickCycle.Create(deviceId);
        database.QuickCycles.Add(created);
        return created;
    }

    private Task<bool> DeviceExistsAsync(DeviceId deviceId, CancellationToken cancellationToken) =>
        database.Devices.AnyAsync(device => device.Id == deviceId, cancellationToken);
}
