using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Platform;

public sealed class SystemSettingsConfiguration : IEntityTypeConfiguration<SystemSettings>
{
    public void Configure(EntityTypeBuilder<SystemSettings> builder)
    {
        builder.HasKey(settings => settings.Id);
        builder.Property(settings => settings.DisplayLanguage).HasMaxLength(8).IsRequired();
        builder.HasOne<View>().WithMany().HasForeignKey(settings => settings.SleepScreenViewId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne<View>().WithMany().HasForeignKey(settings => settings.NothingScheduledScreenViewId).OnDelete(DeleteBehavior.SetNull);
        builder.Ignore(settings => settings.Events);
    }
}
