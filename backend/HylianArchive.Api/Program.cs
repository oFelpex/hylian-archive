using HylianArchive.Api.Data;
using HylianArchive.Api.Endpoints;
using HylianArchive.Api.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);
var connString = builder.Configuration.GetConnectionString("HylianArchive");

var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.WithOrigins(allowedOrigins).WithMethods("GET"));
});

builder.Services.AddOpenApi();

builder.Services.AddSqlite<HylianArchiveContext>(connString);

builder.Services.AddScoped<IEntryService, EntryService>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

await app.MigrateAndSeedAsync();

app.UseCors();

app.MapEntriesEndpoints();

app.Run();

public partial class Program;
