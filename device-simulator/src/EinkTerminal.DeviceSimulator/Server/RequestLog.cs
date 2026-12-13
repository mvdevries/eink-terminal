namespace EinkTerminal.DeviceSimulator.Server;

public sealed record ExchangeRecord(
    DateTimeOffset At,
    string Method,
    string Path,
    int StatusCode,
    IReadOnlyList<KeyValuePair<string, string>> RequestHeaders,
    string? RequestBody,
    string? ResponseBody,
    string? Failure);

public sealed class RequestLog
{
    public const int Capacity = 50;
    public const int MaxBodyLength = 4096;

    private readonly Lock _gate = new();
    private readonly LinkedList<ExchangeRecord> _records = new();

    public void Add(ExchangeRecord record)
    {
        var bounded = record with
        {
            RequestBody = Truncate(record.RequestBody),
            ResponseBody = Truncate(record.ResponseBody),
        };

        lock (_gate)
        {
            _records.AddFirst(bounded);
            while (_records.Count > Capacity)
            {
                _records.RemoveLast();
            }
        }
    }

    public IReadOnlyList<ExchangeRecord> Latest()
    {
        lock (_gate)
        {
            return _records.ToList();
        }
    }

    private static string? Truncate(string? body) =>
        body is { Length: > MaxBodyLength } ? body[..MaxBodyLength] + "…" : body;
}
