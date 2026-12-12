using EinkTerminal.Domain.Apps;
using EinkTerminal.Domain.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EinkTerminal.Infrastructure.Database.Configurations.Rendering;

public sealed class RenderConfiguration : IEntityTypeConfiguration<Render>
{
    public void Configure(EntityTypeBuilder<Render> builder)
    {
        builder.HasKey(render => render.Id);
        builder.Property(render => render.ImagePath).HasMaxLength(512);
        builder.Property(render => render.ContentHash).HasMaxLength(64).IsRequired();
        builder.Property(render => render.Filename).HasMaxLength(31).IsRequired();
        builder.Property(render => render.Status).HasConversion<string>().HasMaxLength(16);
        builder.HasOne<View>().WithMany().HasForeignKey(render => render.ViewId).OnDelete(DeleteBehavior.SetNull);
        builder.HasIndex(render => render.ContentHash);
        builder.HasIndex(render => render.CreatedAt);
        builder.HasIndex(render => render.ExpiresAt);
        builder.Ignore(render => render.Events);
    }
}
