using System.Threading.Channels;

namespace EinkTerminal.DeviceSimulator.Device;

public sealed class WakeSignal(TimeProvider timeProvider)
{
    private readonly Channel<WakeReason> _requests = Channel.CreateBounded<WakeReason>(
        new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropOldest });

    public void Request(WakeReason reason) => _requests.Writer.TryWrite(reason);

    public async Task<WakeReason> WaitAsync(TimeSpan timeout, CancellationToken cancellationToken)
    {
        if (_requests.Reader.TryRead(out var pending))
        {
            return pending;
        }

        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var timer = Task.Delay(timeout, timeProvider, linked.Token);
        var request = _requests.Reader.ReadAsync(linked.Token).AsTask();

        await Task.WhenAny(timer, request);
        await linked.CancelAsync();
        cancellationToken.ThrowIfCancellationRequested();

        return request.IsCompletedSuccessfully ? request.Result : WakeReason.Timer;
    }
}
