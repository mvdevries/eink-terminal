using Jint;
using Jint.Native;
using Jint.Native.Function;
using Jint.Native.Object;
using Jint.Runtime;

namespace EinkTerminal.Infrastructure.Apps.Scripting;

internal static class DataScriptOutput
{
    private const int MaxDepth = 64;

    public static object? ToClrValue(JsValue value) => Convert(value, 0);

    private static object? Convert(JsValue value, int depth)
    {
        if (value is not ObjectInstance instance || HasDirectClrValue(instance))
        {
            return value.ToObject();
        }

        if (depth >= MaxDepth)
        {
            throw new InvalidOperationException("The data script returned data that is nested too deeply.");
        }

        return instance is JsArray array ? ConvertArray(array, depth) : ConvertObject(instance, depth);
    }

    private static bool HasDirectClrValue(ObjectInstance instance) =>
        instance is IJsPrimitive or JsDate or JsRegExp or JsTypedArray or JsArrayBuffer or Function;

    private static object?[] ConvertArray(JsArray array, int depth)
    {
        var items = new object?[array.Length];

        for (var index = 0; index < items.Length; index++)
        {
            items[index] = Convert(array[index], depth + 1);
        }

        return items;
    }

    private static Dictionary<string, object?> ConvertObject(ObjectInstance instance, int depth)
    {
        var properties = new Dictionary<string, object?>();

        foreach (var key in instance.GetOwnPropertyKeys(Types.String))
        {
            if (instance.GetOwnProperty(key).Enumerable)
            {
                properties[key.ToString()] = Convert(instance.Get(key), depth + 1);
            }
        }

        return properties;
    }
}
