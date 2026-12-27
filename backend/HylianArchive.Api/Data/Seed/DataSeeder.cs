using System.Text.Json;
using HylianArchive.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HylianArchive.Api.Data.Seed;

public static class DataSeeder
{
    public static async Task SeedAsync(HylianArchiveContext db)
    {
        if (await db.Games.AnyAsync()) return;

        var pathBOTW = Path.Combine(AppContext.BaseDirectory, "SeedData", "botw-entries.json");
        var pathTOTK = Path.Combine(AppContext.BaseDirectory, "SeedData", "totk-entries.json");

        var botw = new Game { Slug = "botw", Name = "The Legend of Zelda: Breath of the Wild" };
        var totk = new Game { Slug = "totk", Name = "The Legend of Zelda: Tears of the Kingdom" };
        db.Games.AddRange(botw, totk);

        var categories = new Dictionary<string, Category>(StringComparer.OrdinalIgnoreCase)
        {
            ["creatures"] = new Category { Name = "Creatures" },
            ["monsters"] = new Category { Name = "Monsters" },
            ["materials"] = new Category { Name = "Materials" },
            ["equipment"] = new Category { Name = "Equipment" },
            ["treasure"] = new Category { Name = "Treasure" },
        };
        db.Categories.AddRange(categories.Values);

        // Read JSON for BOTW
        var jsonBOTW = await File.ReadAllTextAsync(pathBOTW);
        var entriesBOTW = JsonSerializer.Deserialize<List<SeedEntry>>(jsonBOTW, JsonSerializerOptions.Web)!;

        // var jsonTOTK = await File.ReadAllTextAsync(pathTOTK);
        // var entriesTOTK = JsonSerializer.Deserialize<List<SeedEntry>>(jsonTOTK, JsonSerializerOptions.Web)!;


        // Regions: different names of all CommonLocations
        var regions = entriesBOTW.SelectMany(e => e.CommonLocations).Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(name => name, name => new Region { Name = name, Game = botw }, StringComparer.OrdinalIgnoreCase);

        db.Regions.AddRange(regions.Values);


        // Items
        var items = entriesBOTW
            .SelectMany(e => e.Drops)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                name => name,
                name => new Item { Name = name },
                StringComparer.OrdinalIgnoreCase);

        db.Items.AddRange(items.Values);

        // Entries
        var entries = new Dictionary<string, Entry>(StringComparer.OrdinalIgnoreCase);
        foreach (var seed in entriesBOTW)
        {
            var newEntry = new Entry
            {
                Game = botw,
                Number = seed.Number,
                Name = seed.Name,
                Category = categories[seed.Category],
                Description = seed.Description,
                Regions = [.. seed.CommonLocations.Select(name => new EntryRegion { Region = regions[name] })],
                Drops = [.. seed.Drops.Select(name => new EntryDrop { Item = items[name] })],
                ImgUrl = seed.ImageUrl
            };

            db.Entries.Add(newEntry);
            entries[newEntry.Name] = newEntry;
        }

        // Items that are also compendium entries
        foreach (var item in items.Values)
        {
            if (entries.TryGetValue(item.Name, out var matchingEntry))
                item.Entry = matchingEntry;
        }

        await db.SaveChangesAsync();
    }

    record SeedEntry(
        int Number,
        string Name,
        string Category,
        string Description,
        List<string> CommonLocations,
        List<string> Drops,
        string? ImageUrl);
}