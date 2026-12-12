using EinkTerminal.Domain.Apps;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Apps;

public sealed class ViewConfiguration : IEntityTypeConfiguration<View>
{
    public void Configure(EntityTypeBuilder<View> builder)
    {
        builder.HasKey(view => view.Id);
        builder.Property(view => view.Key).HasMaxLength(64).IsRequired();
        builder.Property(view => view.Name).HasMaxLength(100).IsRequired();
        builder.Property(view => view.Template).HasConversion<string>().HasMaxLength(16);
        builder.Property(view => view.Entry).HasMaxLength(255).IsRequired();
        builder.HasIndex("AppId", nameof(View.Key)).IsUnique();
    }
}
