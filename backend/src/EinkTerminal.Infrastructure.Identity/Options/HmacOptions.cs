namespace EinkTerminal.Infrastructure.Identity.Options;

public sealed class HmacOptions
{
    public const string SectionName = "Hmac";

    public int ClockSkewSeconds { get; set; } = 300;
}
