using EinkTerminal.Domain.Apps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Apps;

public sealed class AppConfiguration : IEntityTypeConfiguration<App>
{
    public void Configure(EntityTypeBuilder<App> builder)
    {
        builder.HasKey(app => app.Id);
        builder.Property(app => app.Slug).HasMaxLength(64).IsRequired();
        builder.Property(app => app.Name).HasMaxLength(100).IsRequired();
        builder.Property(app => app.Path).HasMaxLength(512).IsRequired();
        builder.Property(app => app.Manifest).HasColumnType("jsonb").IsRequired();
        builder.Property(app => app.Version).HasMaxLength(32).IsRequired();
        builder.Property(app => app.Status).HasConversion<string>().HasMaxLength(16);
        builder.Property(app => app.Settings).HasColumnType("jsonb");
        builder.HasIndex(app => app.Slug).IsUnique();
        builder.ComplexProperty(app => app.Source, source =>
        {
            source.Property(value => value.Type).HasConversion<string>().HasMaxLength(16);
            source.Property(value => value.OriginalFileName).HasMaxLength(255);
        });
        builder.HasMany(app => app.Views).WithOne().HasForeignKey("AppId").OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(app => app.Secrets).WithOne().HasForeignKey("AppId").OnDelete(DeleteBehavior.Cascade);
        builder.Ignore(app => app.Events);
    }
}
