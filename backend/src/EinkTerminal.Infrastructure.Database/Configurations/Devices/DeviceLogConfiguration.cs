using EinkTerminal.Domain.Devices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Devices;

public sealed class DeviceLogConfiguration : IEntityTypeConfiguration<DeviceLog>
{
    public void Configure(EntityTypeBuilder<DeviceLog> builder)
    {
        builder.HasKey(log => log.Id);
        builder.Property(log => log.Level).HasMaxLength(16).IsRequired();
        builder.Property(log => log.Message).IsRequired();
        builder.Property(log => log.Payload).HasColumnType("jsonb");
        builder.HasOne<Device>().WithMany().HasForeignKey(log => log.DeviceId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(log => new { log.DeviceId, log.Timestamp });
        builder.Ignore(log => log.Events);
    }
}
