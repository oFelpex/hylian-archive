using HylianArchive.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HylianArchive.Api.Data.Configurations;

public class EntryTranslationConfiguration : IEntityTypeConfiguration<EntryTranslation>
{
    public void Configure(EntityTypeBuilder<EntryTranslation> builder)
    {
        builder.HasIndex(t => new { t.EntryId, t.Language }).IsUnique();
    }
}