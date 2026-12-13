using EinkTerminal.DeviceSimulator.Persistence;

namespace EinkTerminal.DeviceSimulator.Device;

public sealed partial class DeviceLoop(
    DeviceCycle cycle,
    WakeSignal wakeSignal,
    DeviceStateHolder state,
    TimeProvider timeProvider,
    ILogger<DeviceLoop> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var reason = WakeReason.PowerCycle;
        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var sleep = await RunCycleSafelyAsync(reason, stoppingToken);
                reason = await SleepAsync(sleep, stoppingToken);
            }
        }
        catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
        {
        }
    }

    private async Task<TimeSpan> RunCycleSafelyAsync(WakeReason reason, CancellationToken stoppingToken)
    {
        try
        {
            return await cycle.RunAsync(reason, stoppingToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            LogCycleFailed(exception);
            var failed = state.Update(device => device.Fail(exception.Message));
            return DeviceCycle.NextSleep(failed);
        }
    }

    private async Task<WakeReason> SleepAsync(TimeSpan duration, CancellationToken stoppingToken)
    {
        state.Update(device => device.Sleep(timeProvider.GetUtcNow() + duration));
        return await wakeSignal.WaitAsync(duration, stoppingToken);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "The device cycle failed.")]
    private partial void LogCycleFailed(Exception exception);
}
