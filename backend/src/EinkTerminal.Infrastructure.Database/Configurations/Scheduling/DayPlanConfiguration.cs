using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Scheduling;

public sealed class DayPlanConfiguration : IEntityTypeConfiguration<DayPlan>
{
    public void Configure(EntityTypeBuilder<DayPlan> builder)
    {
        builder.HasKey(plan => plan.Id);
        builder.Property(plan => plan.Name).HasMaxLength(100).IsRequired();
        builder.HasOne<Schedule>().WithMany().HasForeignKey(plan => plan.ScheduleId).OnDelete(DeleteBehavior.Cascade);
        builder.OwnsMany(plan => plan.Blocks, block =>
        {
            block.ToTable("Blocks");
            block.WithOwner().HasForeignKey("DayPlanId");
            block.HasKey(value => value.Id);
            block.Property(value => value.Rotation).HasConversion<string>().HasMaxLength(16);
            block.OwnsMany(value => value.Slides, slide =>
            {
                slide.ToTable("Slides");
                slide.WithOwner().HasForeignKey("BlockId");
                slide.HasKey(value => value.Id);
                slide.Property(value => value.Layout).HasConversion<string>().HasMaxLength(16);
                slide.OwnsMany(value => value.Views, view =>
                {
                    view.ToTable("SlideViews");
                    view.WithOwner().HasForeignKey("SlideId");
                    view.HasKey(value => value.Id);
                    view.Property(value => value.Position).HasConversion<string>().HasMaxLength(16);
                    view.Property(value => value.Settings).HasColumnType("jsonb");
                    view.HasOne<View>().WithMany().HasForeignKey(value => value.ViewId).OnDelete(DeleteBehavior.Restrict);
                });
            });
        });
        builder.Ignore(plan => plan.Events);
    }
}
