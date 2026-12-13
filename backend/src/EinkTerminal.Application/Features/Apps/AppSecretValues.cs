using System.Text.Json;
using System.Text.Json.Nodes;

namespace EinkTerminal.Application.Features.Apps;

public static class AppSecretValues
{
    public static JsonDocument ForScript(
        IReadOnlyDictionary<string, string> secrets,
        IReadOnlyList<AppFieldModel> schema)
    {
        var dictionaryKeys = schema.Where(AppDictionary.IsDictionaryField).Select(field => field.Key).ToHashSet();
        var result = new JsonObject();

        foreach (var (key, value) in secrets)
        {
            result[key] = dictionaryKeys.Contains(key) ? DictionaryNode(value) : JsonValue.Create(value);
        }

        return JsonDocument.Parse(result.ToJsonString());
    }

    public static IReadOnlyDictionary<string, string> ForSchema(
        IReadOnlyDictionary<string, string> secrets,
        IReadOnlyList<AppFieldModel> schema)
    {
        var known = schema.Select(field => field.Key).ToHashSet();
        return secrets
            .Where(secret => known.Contains(secret.Key))
            .ToDictionary(secret => secret.Key, secret => secret.Value);
    }

    private static JsonNode DictionaryNode(string value) =>
        AppDictionary.IsValidText(value) ? JsonNode.Parse(value)! : new JsonObject();
}
