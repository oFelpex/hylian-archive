using HylianArchive.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HylianArchive.Api.Data.Configurations;

public class EntryRegionConfiguration : IEntityTypeConfiguration<EntryRegion>
{
    public void Configure(EntityTypeBuilder<EntryRegion> builder)
    {
        builder.HasKey(r => new { r.EntryId, r.RegionId });
    }
}