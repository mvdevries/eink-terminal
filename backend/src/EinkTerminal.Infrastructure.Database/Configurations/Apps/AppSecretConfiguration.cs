using EinkTerminal.Domain.Apps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Apps;

public sealed class AppSecretConfiguration : IEntityTypeConfiguration<AppSecret>
{
    public void Configure(EntityTypeBuilder<AppSecret> builder)
    {
        builder.HasKey(secret => secret.Id);
        builder.Property(secret => secret.Key).HasMaxLength(64).IsRequired();
        builder.Property(secret => secret.ProtectedValue).IsRequired();
        builder.HasIndex("AppId", nameof(AppSecret.Key)).IsUnique();
    }
}
