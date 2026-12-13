using EinkTerminal.Application.Ports;
using EinkTerminal.Domain.Common;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using EinkTerminal.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace EinkTerminal.Application.Features.Devices;

public sealed class ManageDevices(DatabaseContext database, IDeviceDisplayResolver displayResolver)
{
    public const int DefaultLogLimit = 200;

    public async Task<IReadOnlyList<Device>> ListAsync(CancellationToken cancellationToken) =>
        await database.Devices.AsNoTracking().OrderBy(device => device.CreatedAt).ToListAsync(cancellationToken);

    public async Task<Result<Device>> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        return device is null ? DeviceErrors.NotFound : device;
    }

    public async Task<Result<Device>> ClaimAsync(Guid id, string? name, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        if (device is null)
        {
            return DeviceErrors.NotFound;
        }

        var outcome = device.Claim(name);
        if (outcome.IsSuccess)
        {
            await EnsureScheduleAsync(device, cancellationToken);
        }

        return await SaveAsync(device, outcome, cancellationToken);
    }

    public async Task<Result<Device>> RenameAsync(Guid id, string? name, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        return device is null
            ? DeviceErrors.NotFound
            : await SaveAsync(device, device.Rename(name), cancellationToken);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        if (device is null)
        {
            return DeviceErrors.NotFound;
        }

        database.Devices.Remove(device);
        await database.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    public async Task<Result<IReadOnlyList<DeviceLog>>> LogsAsync(
        Guid id,
        string? level,
        int? limit,
        CancellationToken cancellationToken)
    {
        var deviceId = new DeviceId(id);
        if (!await database.Devices.AnyAsync(device => device.Id == deviceId, cancellationToken))
        {
            return DeviceErrors.NotFound;
        }

        var query = database.DeviceLogs.AsNoTracking().Where(log => log.DeviceId == deviceId);
        if (!string.IsNullOrWhiteSpace(level))
        {
            var normalized = DeviceLog.NormalizeLevel(level);
            query = query.Where(log => log.Level == normalized);
        }

        var logs = await query
            .OrderByDescending(log => log.Timestamp)
            .Take(Math.Clamp(limit ?? DefaultLogLimit, 1, DefaultLogLimit))
            .ToListAsync(cancellationToken);
        return logs;
    }

    public async Task<Result<DeviceDisplay>> CurrentAsync(Guid id, CancellationToken cancellationToken)
    {
        var device = await FindAsync(id, cancellationToken);
        return device is null
            ? DeviceErrors.NotFound
            : await displayResolver.ResolveAsync(device, cancellationToken);
    }

    private async Task<Result<Device>> SaveAsync(Device device, Result outcome, CancellationToken cancellationToken)
    {
        if (outcome.IsFailure)
        {
            return outcome.Error;
        }

        await database.SaveChangesAsync(cancellationToken);
        return device;
    }

    private async Task EnsureScheduleAsync(Device device, CancellationToken cancellationToken)
    {
        if (device.ScheduleId is not null)
        {
            return;
        }

        var existing = await database.Schedules
            .Where(schedule => schedule.DeviceId == device.Id)
            .Select(schedule => (ScheduleId?)schedule.Id)
            .SingleOrDefaultAsync(cancellationToken);
        if (existing is not null)
        {
            device.AttachSchedule(existing.Value);
            return;
        }

        var created = Schedule.Create(device.Id);
        database.Schedules.Add(created);
        device.AttachSchedule(created.Id);
    }

    private Task<Device?> FindAsync(Guid id, CancellationToken cancellationToken)
    {
        var deviceId = new DeviceId(id);
        return database.Devices.FirstOrDefaultAsync(device => device.Id == deviceId, cancellationToken);
    }
}
