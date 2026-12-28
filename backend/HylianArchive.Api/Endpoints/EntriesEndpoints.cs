using HylianArchive.Api.Dtos;
using HylianArchive.Api.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace HylianArchive.Api.Endpoints;

public static class EntriesEndpoints
{
    const string GetEntryEndpointName = "GetEntry";

    public static RouteGroupBuilder MapEntriesEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/{game}/entries");

        // GET /api/botw/entries?lang=pt-BR
        group.MapGet("/", async (string game, IEntryService service, string lang = "en") =>
        {
            var entries = await service.GetEntriesAsync(game, lang);
            return entries is null ? Results.NotFound() : Results.Ok(entries);
        });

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
            .WithSummary("Details of a entry");

        return group;
    }
}
