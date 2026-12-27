using Jint;
using Jint.Native;
using Jint.Native.Function;
using Jint.Native.Object;
using Jint.Runtime;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

internal sealed class DataScriptOutput(long maxBytes, CancellationToken cancellationToken)
{
    private const int MaxDepth = 64;
    private const int MinimumValueBytes = 1;
    private const int QuotesBytes = 2;
    private const int BracketsBytes = 2;
    private const int KeyPunctuationBytes = 3;

    private long _minimumBytes;

    public object? ToClrValue(JsValue value) => Convert(value, 0);

    private object? Convert(JsValue value, int depth)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (value is not ObjectInstance instance || HasDirectClrValue(instance))
        {
            return ConvertDirectValue(value);
        }

        if (depth >= MaxDepth)
        {
            throw new InvalidOperationException("The data script returned data that is nested too deeply.");
        }

        CountBytes(BracketsBytes);

        return instance is JsArray array ? ConvertArray(array, depth) : ConvertObject(instance, depth);
    }

    private static bool HasDirectClrValue(ObjectInstance instance) =>
        instance is IJsPrimitive or JsDate or JsRegExp or JsTypedArray or JsArrayBuffer or Function;

    private object? ConvertDirectValue(JsValue value)
    {
        var converted = value.ToObject();
        CountBytes(MinimumBytesOf(converted));

        return converted;
    }

    private static long MinimumBytesOf(object? converted) =>
        converted switch
        {
            string text => text.Length + QuotesBytes,
            Array items => items.Length,
            _ => MinimumValueBytes,
        };

    private void CountBytes(long bytes)
    {
        EnsureFits(bytes);
        _minimumBytes += bytes;
    }

    private void EnsureFits(long bytes)
    {
        if (_minimumBytes + bytes > maxBytes)
        {
            throw new DataScriptOutputTooLargeException();
        }
    }

    private object?[] ConvertArray(JsArray array, int depth)
    {
        EnsureFits((long)array.Length * MinimumValueBytes);
        var items = new object?[array.Length];

        for (var index = 0; index < items.Length; index++)
        {
            items[index] = Convert(array[index], depth + 1);
        }

        return items;
    }

    private Dictionary<string, object?> ConvertObject(ObjectInstance instance, int depth)
    {
        var properties = new Dictionary<string, object?>();

        foreach (var key in instance.GetOwnPropertyKeys(Types.String))
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (instance.GetOwnProperty(key).Enumerable)
            {
                var name = key.ToString();
                CountBytes(name.Length + KeyPunctuationBytes);
                properties[name] = Convert(instance.Get(key), depth + 1);
            }
        }

        return properties;
    }
}
