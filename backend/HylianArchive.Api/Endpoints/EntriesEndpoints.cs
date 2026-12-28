using HylianArchive.Api.Dtos;
using HylianArchive.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HylianArchive.Api.Endpoints;

public static class EntriesEndpoints
{
    const string GetEntriesEndpointName = "GetEntries";
    const string GetEntryEndpointName = "GetEntry";

    public static RouteGroupBuilder MapEntriesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/{game}/entries");

        // GET /api/botw/entries?lang=pt-BR
        group
            .MapGet(
                "/",
                async Task<Results<Ok<PagedResult<EntrySummaryDto>>, NotFound>> (
                    string game,
                    [AsParameters] EntryQuery query,
                    IEntryService service
                ) =>
                {
                    var result = await service.GetEntriesAsync(game, query);
                    return result is null ? TypedResults.NotFound() : TypedResults.Ok(result);
                }
            )
            .WithName(GetEntriesEndpointName)
            .WithSummary("List of entries;");

        // GET /api/botw/entries/1?lang=pt-BR
        group
            .MapGet(
                "/{id:int}",
                async Task<Results<Ok<EntryDetailDto>, NotFound>> (
                    string game,
                    int id,
                    IEntryService service,
                    string lang = "en"
                ) =>
                {
                    var entry = await service.GetEntryAsync(game, id, lang);
                    return entry is null ? TypedResults.NotFound() : TypedResults.Ok(entry);
                }
            )
            .WithName(GetEntryEndpointName)
            .WithSummary("Details of an entry");

        return group;
    }
}
