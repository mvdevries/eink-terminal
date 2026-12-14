using System.Text.Json;

namespace EinkTerminal.Application.Features.Rendering;

public sealed record DeviceScreenState(
    string State,
    DateTimeOffset Now,
    DateTimeOffset? SleepFrom,
    DateTimeOffset? SleepUntil,
    string? NextSlideName,
    int AppCount,
    string TimeZone)
{
    public const string SleepingState = "sleeping";
    public const string NothingScheduledState = "nothingScheduled";

    private const int MaxTextLength = 200;

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public string ToJson() => JsonSerializer.Serialize(this, JsonOptions);

    public DeviceScreenState WithoutMoment() => this with { Now = default };

    public static DeviceScreenState? TryParse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            var state = JsonSerializer.Deserialize<DeviceScreenState>(json, JsonOptions);
            return state is not null && IsValid(state) ? state : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static bool IsValid(DeviceScreenState state) =>
        state.State is SleepingState or NothingScheduledState
        && state.AppCount >= 0
        && state.TimeZone is { Length: <= MaxTextLength }
        && (state.NextSlideName is null || state.NextSlideName.Length <= MaxTextLength);
}
