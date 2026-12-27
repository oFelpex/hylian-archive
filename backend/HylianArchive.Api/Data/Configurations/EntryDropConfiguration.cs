using HylianArchive.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HylianArchive.Api.Data.Configurations;

public class EntryDropConfiguration : IEntityTypeConfiguration<EntryDrop>
{
    public void Configure(EntityTypeBuilder<EntryDrop> builder)
    {
        builder.HasKey(d => new { d.EntryId, d.ItemId });

        // Monstre => drops
        builder.HasOne(d => d.Entry)
            .WithMany(e => e.Drops)
            .HasForeignKey(d => d.EntryId);

        // Item => monsters that drop them
        builder.HasOne(d => d.Item)
            .WithMany(e => e.DroppedBy)
            .HasForeignKey(d => d.ItemId);
    }
}