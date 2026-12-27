using HylianArchive.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HylianArchive.Api.Data.Configurations;

public class EntryDropConfiguration : IEntityTypeConfiguration<EntryDrop>
{
    public void Configure(EntityTypeBuilder<EntryDrop> builder)
    {
        builder.HasKey(d => new { d.EntryId, d.MaterialId });

        // Monstre => drops
        builder.HasOne(d => d.Entry)
            .WithMany(e => e.Drops)
            .HasForeignKey(d => d.EntryId);

        // Material => monsters that drop them
        builder.HasOne(d => d.Material)
            .WithMany(e => e.DroppedBy)
            .HasForeignKey(d => d.MaterialId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}