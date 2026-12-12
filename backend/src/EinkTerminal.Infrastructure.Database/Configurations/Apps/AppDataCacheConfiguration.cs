using EinkTerminal.Domain.Apps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Apps;

public sealed class AppDataCacheConfiguration : IEntityTypeConfiguration<AppDataCache>
{
    public void Configure(EntityTypeBuilder<AppDataCache> builder)
    {
        builder.HasKey(cache => cache.Id);
        builder.Property(cache => cache.SettingsHash).HasMaxLength(64).IsRequired();
        builder.Property(cache => cache.Data).HasColumnType("jsonb").IsRequired();
        builder.HasOne<App>().WithMany().HasForeignKey(cache => cache.AppId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(cache => new { cache.AppId, cache.SettingsHash }).IsUnique();
        builder.Ignore(cache => cache.Events);
    }
}
