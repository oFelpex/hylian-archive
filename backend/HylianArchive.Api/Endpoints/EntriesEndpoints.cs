using HylianArchive.Api.Services;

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
                async (string game, int id, IEntryService service, string lang = "en") =>
                {
                    var entry = await service.GetEntryAsync(game, id, lang);
                    return entry is null ? Results.NotFound() : Results.Ok(entry);
                }
            )
            .WithName(GetEntryEndpointName);

        return group;
    }
}
