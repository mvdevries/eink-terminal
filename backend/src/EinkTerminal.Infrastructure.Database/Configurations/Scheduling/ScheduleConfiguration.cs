using EinkTerminal.Domain.Devices;
using EinkTerminal.Domain.Scheduling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Scheduling;

public sealed class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
{
    public void Configure(EntityTypeBuilder<Schedule> builder)
    {
        builder.HasKey(schedule => schedule.Id);
        builder.HasOne<Device>().WithOne().HasForeignKey<Schedule>(schedule => schedule.DeviceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(schedule => schedule.DeviceId).IsUnique();
        builder.OwnsMany(schedule => schedule.Days, day =>
        {
            day.ToTable("ScheduleDays");
            day.WithOwner().HasForeignKey("ScheduleId");
            day.HasKey(value => value.Id);
            day.Property(value => value.Weekday).HasConversion<string>().HasMaxLength(16);
            day.HasOne<DayPlan>().WithMany().HasForeignKey(value => value.DayPlanId).OnDelete(DeleteBehavior.Restrict);
            day.HasIndex("ScheduleId", nameof(ScheduleDay.Weekday), nameof(ScheduleDay.DayPlanId)).IsUnique();
        });
        builder.Ignore(schedule => schedule.Events);
    }
}
