using EinkTerminal.Domain.Devices;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Devices;

public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.HasKey(device => device.Id);
        builder.Property(device => device.MacAddress).HasMaxLength(32).IsRequired();
        builder.Property(device => device.Name).HasMaxLength(100);
        builder.Property(device => device.Model).HasMaxLength(32).IsRequired();
        builder.HasIndex(device => device.MacAddress).IsUnique();
        builder.ComplexProperty(device => device.Status, status =>
        {
            status.Property(value => value.FirmwareVersion).HasMaxLength(32);
        });
        builder.ComplexProperty(device => device.Pairing, pairing =>
        {
            pairing.Property(value => value.AccessToken).HasMaxLength(128).IsRequired();
            pairing.Property(value => value.FriendlyId).HasMaxLength(32).IsRequired();
            pairing.Property(value => value.Status).HasConversion<string>().HasMaxLength(16);
        });
        builder.Ignore(device => device.Events);
    }
}
