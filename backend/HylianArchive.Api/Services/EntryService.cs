using HylianArchive.Api.Data;
using HylianArchive.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HylianArchive.Api.Services;

public class EntryService(HylianArchiveContext db) : IEntryService
{
    public async Task<List<EntrySummaryDto>?> GetEntriesAsync(string gameSlug, string language)
    {
        var gameExists = await db.Games.AnyAsync(g => g.Slug == gameSlug);
        if (!gameExists)
            return null;

        return await db
            .Entries.Where(e => e.Game!.Slug == gameSlug)
            .OrderBy(e => e.Number)
            .Select(e => new EntrySummaryDto(
                e.Id,
                e.Number,
                e.Translations.Where(t => t.Language == language)
                    .Select(t => t.Name)
                    .FirstOrDefault()
                    ?? e.Name,
                e.Category!.Name,
                e.ImgUrl
            ))
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<EntryDetailDto?> GetEntryAsync(string gameSlug, int id, string language)
    {
        return await db
            .Entries.Where(e => e.Game!.Slug == gameSlug && e.Id == id)
            .Select(e => new EntryDetailDto(
                e.Id,
                e.Number,
                e.Translations.Where(t => t.Language == language)
                    .Select(t => t.Name)
                    .FirstOrDefault()
                    ?? e.Name,
                e.Category!.Name,
                e.Translations.Where(t => t.Language == language)
                    .Select(t => t.Description)
                    .FirstOrDefault()
                    ?? e.Description,
                e.ImgUrl,
                e.Regions.Select(r => r.Region!.Name).ToList(),
                e.Drops.Select(d => new DropDto(d.Item!.Name, d.Item.EntryId)).ToList(),
                db.Items.Where(i => i.EntryId == e.Id)
                    .SelectMany(i => i.DroppedBy)
                    .Select(d => new EntryRefDto(d.Entry!.Id, d.Entry.Name))
                    .ToList(),
                e.Locations.Select(l => new MapLocationDto(
                        l.Region!.Name,
                        l.Layer.ToString(),
                        l.X,
                        l.Y
                    ))
                    .ToList()
            ))
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }
}
