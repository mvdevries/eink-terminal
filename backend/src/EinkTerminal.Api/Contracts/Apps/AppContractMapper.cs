using EinkTerminal.Application.Features.Apps;

namespace EinkTerminal.Api.Contracts.Apps;

public static class AppContractMapper
{
    public static AppSummaryResponse ToResponse(AppSummary summary) =>
        new(
            summary.Id,
            summary.Slug,
            summary.Name,
            summary.Version,
            summary.Status,
            summary.LastError,
            summary.ViewCount,
            summary.UsedInCount,
            summary.Templates);

    public static AppResponse ToResponse(AppDetail detail) =>
        new(
            detail.Id,
            detail.Slug,
            detail.Name,
            detail.Version,
            detail.Status,
            detail.LastError,
            detail.Views.Select(view => new ViewResponse(view.Id, view.Key, view.Name, view.Template, view.Preview is not null)).ToList(),
            detail.Files,
            detail.SettingsSchema.Select(ToFieldResponse).ToList(),
            detail.SecretsSchema.Select(ToFieldResponse).ToList(),
            detail.Settings,
            detail.SecretKeysSet,
            new AppSourceResponse(detail.Source.Type, detail.Source.OriginalFileName, detail.Source.ImportedAt),
            detail.UsedIn.Select(usage => new UsedInResponse(
                usage.DayPlanId,
                usage.DayPlanName,
                usage.BlockId,
                usage.SlideId,
                usage.ViewKey)).ToList(),
            detail.DataTtlSeconds);

    private static SettingFieldResponse ToFieldResponse(AppFieldModel field) =>
        new(
            field.Key,
            field.Label ?? field.Key,
            field.Type,
            field.Required,
            field.Default,
            field.Options,
            field.Min,
            field.Max);
}
