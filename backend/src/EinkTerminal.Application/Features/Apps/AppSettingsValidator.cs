using System.Text.Json;
using EinkTerminal.Domain.Common;

namespace EinkTerminal.Application.Features.Apps;

public static class AppSettingsValidator
{
    public static Result Validate(JsonElement settings, IReadOnlyList<AppFieldModel> schema)
    {
        if (settings.ValueKind != JsonValueKind.Object)
        {
            return AppErrors.ManifestFieldInvalid("settings");
        }

        var known = schema.Select(field => field.Key).ToHashSet();

        foreach (var property in settings.EnumerateObject())
        {
            if (!known.Contains(property.Name))
            {
                return AppErrors.SettingNotInSchema(property.Name);
            }
        }

        foreach (var field in schema)
        {
            var present = settings.TryGetProperty(field.Key, out var value)
                && value.ValueKind is not JsonValueKind.Null;

            if (field.Required && !present)
            {
                return AppErrors.SettingRequired(field.Key);
            }

            if (present && IsOutOfRange(field, value))
            {
                return AppErrors.SettingOutOfRange(field.Key);
            }

            if (present && AppDictionary.IsDictionaryField(field) && !AppDictionary.IsValid(value))
            {
                return AppErrors.SettingNotADictionary(field.Key);
            }
        }

        return Result.Success();
    }

    private static bool IsOutOfRange(AppFieldModel field, JsonElement value)
    {
        if (value.ValueKind != JsonValueKind.Number || !value.TryGetDouble(out var number))
        {
            return false;
        }

        if (field.Min is { } min && number < min)
        {
            return true;
        }

        return field.Max is { } max && number > max;
    }
}
