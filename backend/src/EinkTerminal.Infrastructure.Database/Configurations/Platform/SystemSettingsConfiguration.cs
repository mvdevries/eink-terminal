using EinkTerminal.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Platform;

public sealed class SystemSettingsConfiguration : IEntityTypeConfiguration<SystemSettings>
{
    public void Configure(EntityTypeBuilder<SystemSettings> builder)
    {
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.IdleMessage).HasMaxLength(200).IsRequired();
        builder.Property(settings => settings.TimeZone).HasMaxLength(64).IsRequired();
        builder.Ignore(settings => settings.Events);
    }
}
