using EinkTerminal.Domain.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Identity;

public sealed class ApiTokenConfiguration : IEntityTypeConfiguration<ApiToken>
{
    public void Configure(EntityTypeBuilder<ApiToken> builder)
    {
        builder.HasKey(token => token.Id);
        builder.Property(token => token.Name).HasMaxLength(100).IsRequired();
        builder.Property(token => token.KeyId).HasMaxLength(64).IsRequired();
        builder.Property(token => token.ProtectedSecret).IsRequired();
        builder.HasIndex(token => token.KeyId).IsUnique();
        builder.Ignore(token => token.Events);
    }
}
