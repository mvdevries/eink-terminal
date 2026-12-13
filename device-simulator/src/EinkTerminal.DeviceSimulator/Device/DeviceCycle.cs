using EinkTerminal.DeviceSimulator.Imaging;
using EinkTerminal.DeviceSimulator.Persistence;
using EinkTerminal.DeviceSimulator.Server;

namespace EinkTerminal.DeviceSimulator.Device;

public sealed class DeviceCycle(
    DeviceStateHolder state,
    TrmnlServerClient server,
    ImageStore images,
    TimeProvider timeProvider)
{
    public const string ErrorLevel = "error";
    public const int SimulatedFreeHeapBytes = 120_000;

    private static readonly int[] StatusesWithoutLog = [401, 403];

    public async Task<TimeSpan> RunAsync(WakeReason reason, CancellationToken cancellationToken)
    {
        var awake = state.Update(current => current.Wake(reason, timeProvider.GetUtcNow()));
        var registered = awake.Registration.HasApiKey || await RegisterAsync(cancellationToken);
        if (!registered)
        {
            return SetupRetrySleep(state.Current);
        }

        await PollDisplayAsync(reason, cancellationToken);
        return NextSleep(state.Current);
    }

    public static TimeSpan NextSleep(DeviceState current) =>
        SleepDuration.From(current.Screen.RefreshRateSeconds, current.Settings.SpeedFactor);

    public static TimeSpan SetupRetrySleep(DeviceState current) =>
        SleepDuration.From(current.Settings.SetupRetrySeconds, current.Settings.SpeedFactor);

    private async Task<bool> RegisterAsync(CancellationToken cancellationToken)
    {
        var current = state.Update(device => device.EnterPhase(DevicePhase.Registering));
        var reply = await server.SetupAsync(current, cancellationToken);
        if (!reply.IsOk || string.IsNullOrWhiteSpace(reply.Body!.ApiKey))
        {
            state.Update(device => device.ForgetRegistration().Fail(DescribeSetupFailure(reply)));
            return false;
        }

        state.Update(device => device with { Registration = ToPendingRegistration(reply.Body!) });
        return true;
    }

    private async Task PollDisplayAsync(WakeReason reason, CancellationToken cancellationToken)
    {
        var current = state.Update(device => device.EnterPhase(DevicePhase.Polling));
        var reply = await server.DisplayAsync(current, reason, cancellationToken);
        if (!reply.IsOk)
        {
            await ReportFailureAsync(DescribeFailure(ServerUri.DisplayPath, reply.StatusCode, reply.Failure), reply.StatusCode, reason, cancellationToken);
            return;
        }

        var display = reply.Body!;
        if (display.ResetFirmware == true)
        {
            state.Update(device => device.ForgetRegistration());
            return;
        }

        state.Update(device => ApplyDisplay(device, display));
        if (display.Status is null or DisplayResponse.ShowImageStatus)
        {
            await ShowImageAsync(display, reason, cancellationToken);
        }
    }

    private async Task ShowImageAsync(DisplayResponse display, WakeReason reason, CancellationToken cancellationToken)
    {
        var current = state.Current;
        if (IsAlreadyShown(current, display.Filename))
        {
            state.Update(device => device with { Screen = device.Screen with { LastDownloadSkipped = true } });
            return;
        }

        var imageUri = ServerUri.ResolveImage(current.Settings.ServerUrl, display.ImageUrl);
        if (imageUri is null)
        {
            await ReportFailureAsync("The display response has no valid image_url.", ServerStatus.Ok, reason, cancellationToken);
            return;
        }

        var download = await server.DownloadImageAsync(imageUri, cancellationToken);
        if (!download.IsOk)
        {
            await ReportFailureAsync(DescribeFailure("image download", download.StatusCode, download.Failure), download.StatusCode, reason, cancellationToken);
            return;
        }

        if (!ImageInspector.FitsOnDevice(download.Content!))
        {
            await ReportFailureAsync($"The image is too large for the device ({download.Content!.Length} bytes).", ServerStatus.Ok, reason, cancellationToken);
            return;
        }

        await StoreImageAsync(display, download, cancellationToken);
    }

    private async Task StoreImageAsync(DisplayResponse display, ImageDownload download, CancellationToken cancellationToken)
    {
        await images.SaveAsync(download.Content!, cancellationToken);
        var decoder = ImageInspector.DecoderContentType(download.ContentType);
        var description = ImageInspector.Describe(download.Content!, decoder);
        state.Update(device => device with
        {
            Screen = device.Screen with
            {
                Filename = display.Filename,
                ImageUrl = display.ImageUrl,
                ImageContentType = decoder,
                Image = description,
                ImageVersion = device.Screen.ImageVersion + 1,
                LastDownloadSkipped = false,
            },
        });
    }

    private bool IsAlreadyShown(DeviceState current, string? filename) =>
        !string.IsNullOrEmpty(filename)
        && string.Equals(filename, current.Screen.Filename, StringComparison.Ordinal)
        && images.HasImage;

    private async Task ReportFailureAsync(string message, int statusCode, WakeReason reason, CancellationToken cancellationToken)
    {
        var current = state.Update(device => device.Fail(message));
        if (!current.Registration.HasApiKey || StatusesWithoutLog.Contains(statusCode))
        {
            return;
        }

        await server.SendLogAsync(current, ToLogEntry(current, message, reason), cancellationToken);
    }

    private LogPayloadEntry ToLogEntry(DeviceState current, string message, WakeReason reason) => new(
        message,
        ErrorLevel,
        timeProvider.GetUtcNow().ToUnixTimeSeconds(),
        current.Settings.BatteryVoltage,
        current.Settings.Rssi,
        current.Settings.FirmwareVersion,
        current.Screen.RefreshRateSeconds,
        reason.ToUpdateSource(),
        SimulatedFreeHeapBytes);

    private static DeviceState ApplyDisplay(DeviceState device, DisplayResponse display) => device with
    {
        Screen = display.RefreshRate is > 0
            ? device.Screen with { RefreshRateSeconds = display.RefreshRate.Value }
            : device.Screen,
        Registration = device.Registration with { Status = RegistrationFrom(device.Registration, display) },
    };

    private static RegistrationStatus RegistrationFrom(DeviceRegistration registration, DisplayResponse display)
    {
        if (display.Status == DisplayResponse.NotRegisteredStatus)
        {
            return RegistrationStatus.Pending;
        }

        return string.Equals(display.ImageUrl, registration.SetupImageUrl, StringComparison.Ordinal)
            ? RegistrationStatus.Pending
            : RegistrationStatus.Linked;
    }

    private static DeviceRegistration ToPendingRegistration(SetupResponse setup) => new()
    {
        Status = RegistrationStatus.Pending,
        ApiKey = setup.ApiKey,
        FriendlyId = setup.FriendlyId,
        SetupImageUrl = setup.ImageUrl,
    };

    private static string DescribeSetupFailure(ServerReply<SetupResponse> reply) => reply.StatusCode switch
    {
        ServerStatus.NotFound => "The server does not know this device (404).",
        ServerStatus.Ok => "The setup response has no api_key.",
        _ => DescribeFailure(ServerUri.SetupPath, reply.StatusCode, reply.Failure),
    };

    private static string DescribeFailure(string action, int statusCode, string? failure) =>
        failure is null ? $"{action} returned status {statusCode}." : $"{action} failed: {failure}";
}
