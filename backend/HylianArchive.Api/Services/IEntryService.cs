using HylianArchive.Api.Dtos;

namespace HylianArchive.Api.Services;

public interface IEntryService
{
    Task<PagedResult<EntrySummaryDto>?> GetEntriesAsync(string gameSlug, EntryQuery query);
    Task<EntryDetailDto?> GetEntryAsync(string gameSlug, int id, string language);
}
