using Microsoft.EntityFrameworkCore;
using HylianArchive.Api.Entities;

namespace HylianArchive.Api.Data;

public class HylianArchiveContext(DbContextOptions<HylianArchiveContext> options) : DbContext(options)
{
    public DbSet<Game> Games => Set<Game>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<EntryRegion> EntryRegions => Set<EntryRegion>();
    public DbSet<Entry> Entries => Set<Entry>();
    public DbSet<EntryLocation> EntryLocations => Set<EntryLocation>();
    public DbSet<EntryTranslation> EntryTranslations => Set<EntryTranslation>();
    public DbSet<EntryDrop> EntryDrops => Set<EntryDrop>();
    public DbSet<Item> Items => Set<Item>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(HylianArchiveContext).Assembly);
    }
}
