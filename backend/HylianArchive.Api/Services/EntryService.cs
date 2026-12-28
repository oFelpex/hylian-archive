using HylianArchive.Api.Data;
using HylianArchive.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace HylianArchive.Api.Services;

public class EntryService(HylianArchiveContext db) : IEntryService
{
    public async Task<PagedResult<EntrySummaryDto>?> GetEntriesAsync(
        string gameSlug,
        EntryQuery query
    )
    {
        var gameExists = await db.Games.AnyAsync(g => g.Slug == gameSlug);
        if (!gameExists)
            return null;

        // Protect against absurd values (page=0, pageSize=100000)
        var page = Math.Max(query.Page, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, 100);

        // The consult begins only with the game filter...
        var entries = db.Entries.Where(e => e.Game!.Slug == gameSlug);

        // ...and gains more conditions only if the parameter is provided
        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var category = query.Category.ToLower();
            entries = entries.Where(e => e.Category!.Name.ToLower() == category);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var pattern = $"%{query.Search}%";
            entries = entries.Where(e =>
                EF.Functions.Like(e.Name, pattern)
                || e.Translations.Any(t =>
                    t.Language == query.Lang && EF.Functions.Like(t.Name, pattern)
                )
            );
        }

        // Count total BEFORE applying Skip/Take for pagination
        var totalCount = await entries.CountAsync();

        var items = await entries
            .OrderBy(e => e.Number)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(e => new EntrySummaryDto(
                e.Id,
                e.Number,
                e.Translations.Where(t => t.Language == query.Lang)
                    .Select(t => t.Name)
                    .FirstOrDefault()
                    ?? e.Name,
                e.Category!.Name,
                e.ImgUrl
            ))
            .AsNoTracking()
            .ToListAsync();

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResult<EntrySummaryDto>(items, page, pageSize, totalCount, totalPages);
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
