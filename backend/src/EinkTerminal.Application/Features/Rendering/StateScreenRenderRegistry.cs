using System.Collections.Concurrent;
using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Rendering;
using EinkTerminal.Domain.Scheduling;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record StateScreenRender(ScheduleOutcome State, ViewId ViewId, RenderId RenderId);

public sealed class StateScreenRenderRegistry
{
    private readonly ConcurrentDictionary<DeviceId, StateScreenRender> _renders = new();

    public void Record(DeviceId deviceId, StateScreenRender render) => _renders[deviceId] = render;

    public void Forget(DeviceId deviceId) => _renders.TryRemove(deviceId, out _);

    public RenderId? Find(DeviceId deviceId, ScheduleOutcome state, ViewId viewId) =>
        _renders.TryGetValue(deviceId, out var render) && render.State == state && render.ViewId == viewId
            ? render.RenderId
            : null;
}
