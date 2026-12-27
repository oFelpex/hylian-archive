using HylianArchive.Api.Data;

var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetConnectionString("HylianArchive");
builder.Services.AddSqlite<HylianArchiveContext>(connString);

var app = builder.Build();

await app.MigrateAndSeedAsync();

app.MapGet("/", () => { });

app.Run();