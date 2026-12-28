namespace HylianArchive.Api.Dtos;

public record EntryQuery(
    string? Category = null,
    string? Search = null,
    int Page = 1,
    int PageSize = 24,
    string Lang = "en"
);
