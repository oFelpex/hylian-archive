using HylianArchive.Api.Data.Seed;
using Microsoft.EntityFrameworkCore;

namespace HylianArchive.Api.Data;

public static class DataExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HylianArchiveContext>();

        await db.Database.MigrateAsync();
        await DataSeeder.SeedAsync(db);
    }
}