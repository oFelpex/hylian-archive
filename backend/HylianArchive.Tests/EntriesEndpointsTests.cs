using System.Net;
using System.Net.Http.Json;
using HylianArchive.Api.Dtos;

namespace HylianArchive.Tests;

public class EntriesEndpointsTests(HylianApiFactory factory) : IClassFixture<HylianApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetEntries_ReturnsFirstPageWithTotalCount()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<EntrySummaryDto>>(
            "/api/botw/entries"
        );

        Assert.NotNull(result);
        Assert.Equal(389, result.TotalCount);
        Assert.Equal(24, result.Items.Count);
        Assert.Equal(17, result.TotalPages);
    }

    [Fact]
    public async Task GetEntries_UnknownGame_Returns404()
    {
        var response = await _client.GetAsync("/api/zelda1/entries");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetEntries_FilterByCategory_ReturnsOnlyThatCategory()
    {
        var result = await _client.GetFromJsonAsync<PagedResult<EntrySummaryDto>>(
            "/api/botw/entries?category=monsters&pageSize=100"
        );

        Assert.NotNull(result);
        Assert.NotEmpty(result.Items);
        Assert.All(result.Items, e => Assert.Equal("Monsters", e.Category));
    }

    [Fact]
    public async Task GetEntry_Bokoblin_ReturnsDetailsWithDrops()
    {
        var search = await _client.GetFromJsonAsync<PagedResult<EntrySummaryDto>>(
            "/api/botw/entries?search=bokoblin"
        );
        var bokoblin = search!.Items.Single(e => e.Name == "bokoblin");

        var detail = await _client.GetFromJsonAsync<EntryDetailDto>(
            $"/api/botw/entries/{bokoblin.Id}"
        );

        Assert.NotNull(detail);
        Assert.Contains(detail.Drops, d => d.Name == "bokoblin horn" && d.EntryId == null);
    }

    [Fact]
    public async Task GetEntry_UnknownId_Returns404()
    {
        var response = await _client.GetAsync("/api/botw/entries/99999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
