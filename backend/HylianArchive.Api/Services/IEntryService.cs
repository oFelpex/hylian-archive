using HylianArchive.Api.Dtos;

namespace HylianArchive.Api.Services;

public interface IEntryService
{
    Task<List<EntrySummaryDto>?> GetEntriesAsync(string gameSlug, string language);
    Task<EntryDetailDto?> GetEntryAsync(string gameSlug, int id, string language);
}
