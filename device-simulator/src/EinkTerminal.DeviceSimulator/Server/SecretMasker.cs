using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace EinkTerminal.DeviceSimulator.Server;

public static class SecretMasker
{
    public const string Mask = "••••";
    public const int VisibleCharacters = 4;

    private static readonly string[] SecretHeaders = [FirmwareHeaders.AccessToken];
    private static readonly string[] SecretFields = ["api_key"];
    private static readonly JsonSerializerOptions IndentedJson = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string MaskToken(string? token)
    {
        if (string.IsNullOrEmpty(token))
        {
            return string.Empty;
        }

        return token.Length <= VisibleCharacters ? Mask : Mask + token[^VisibleCharacters..];
    }

    public static IReadOnlyList<KeyValuePair<string, string>> MaskHeaders(IEnumerable<KeyValuePair<string, string>> headers) =>
        headers.Select(header => IsSecretHeader(header.Key)
            ? new KeyValuePair<string, string>(header.Key, MaskToken(header.Value))
            : header).ToList();

    public static string MaskJsonBody(string body)
    {
        try
        {
            var node = JsonNode.Parse(body);
            if (node is not JsonObject json)
            {
                return body;
            }

            MaskFields(json);
            return json.ToJsonString(IndentedJson);
        }
        catch (JsonException)
        {
            return body;
        }
    }

    private static void MaskFields(JsonObject json)
    {
        foreach (var field in SecretFields)
        {
            if (json[field] is JsonValue value && value.TryGetValue<string>(out var secret))
            {
                json[field] = MaskToken(secret);
            }
        }
    }

    private static bool IsSecretHeader(string name) =>
        SecretHeaders.Any(secret => string.Equals(secret, name, StringComparison.OrdinalIgnoreCase));
}
