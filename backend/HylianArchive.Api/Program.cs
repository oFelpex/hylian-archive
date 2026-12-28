using HylianArchive.Api.Data;
using HylianArchive.Api.Endpoints;
using HylianArchive.Api.Services;

var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetConnectionString("HylianArchive");
builder.Services.AddSqlite<HylianArchiveContext>(connString);

builder.Services.AddScoped<IEntryService, EntryService>();
var app = builder.Build();

await app.MigrateAndSeedAsync();

app.MapEntriesEndpoints();

app.Run();
