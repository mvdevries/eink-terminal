using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Devices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Devices;

public sealed class QuickCycleConfiguration : IEntityTypeConfiguration<QuickCycle>
{
    public void Configure(EntityTypeBuilder<QuickCycle> builder)
    {
        builder.HasKey(cycle => cycle.Id);
        builder.HasOne<Device>().WithOne().HasForeignKey<QuickCycle>(cycle => cycle.DeviceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(cycle => cycle.DeviceId).IsUnique();
        builder.OwnsMany(cycle => cycle.Views, view =>
        {
            view.ToTable("QuickCycleViews");
            view.WithOwner().HasForeignKey("QuickCycleId");
            view.HasKey(value => value.Id);
            view.HasOne<View>().WithMany().HasForeignKey(value => value.ViewId).OnDelete(DeleteBehavior.Cascade);
            view.HasIndex("QuickCycleId", nameof(QuickCycleView.ViewId)).IsUnique();
        });
        builder.Ignore(cycle => cycle.Events);
    }
}
