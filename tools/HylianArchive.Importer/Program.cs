using System.Text.Encodings.Web;
using System.Text.Json;

// Importador único: baixa o compêndio da Hyrule Compendium API
// e grava data/botw-entries.json e data/totk-entries.json.
// Uso (dentro de tools/HylianArchive.Importer):  dotnet run
// Pasta de saída opcional:                     dotnet run -- C:\outra\pasta

var outputDir = args.Length > 0 ? args[0] : Path.Combine("..", "..", "data");
Directory.CreateDirectory(outputDir);

using var http = new HttpClient
{
    BaseAddress = new Uri("https://api.hyrule-compendium.com/v3/"),
    Timeout = TimeSpan.FromSeconds(60)
};

var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    // Mantém acentos e caracteres especiais legíveis no arquivo
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

foreach (var game in new[] { "botw", "totk" })
{
    Console.WriteLine($"Baixando {game}...");

    using var response = await http.GetAsync($"compendium/all?game={game}");
    response.EnsureSuccessStatusCode(); // lança erro se a API responder 404, 500...

    await using var stream = await response.Content.ReadAsStreamAsync();
    using var doc = await JsonDocument.ParseAsync(stream);

    // A resposta vem no formato { "data": [ { ...entrada... }, ... ] }
    var entries = doc.RootElement.GetProperty("data")
        .EnumerateArray()
        .Select(e => new SeedEntry(
            Number: e.GetProperty("id").GetInt32(),
            Name: GetString(e, "name") ?? "",
            Category: GetString(e, "category") ?? "",
            Description: GetString(e, "description"),
            CommonLocations: GetStringArray(e, "common_locations"),
            Drops: GetStringArray(e, "drops"),
            ImageUrl: GetString(e, "image")))
        .OrderBy(e => e.Number)
        .ToList();

    var path = Path.Combine(outputDir, $"{game}-entries.json");
    await File.WriteAllTextAsync(path, JsonSerializer.Serialize(entries, jsonOptions));

    Console.WriteLine($"  {entries.Count} entradas salvas em {Path.GetFullPath(path)}");
}

Console.WriteLine("Pronto!");

// Lê um campo de texto; devolve null se ele não existir na entrada
static string? GetString(JsonElement e, string prop) =>
    e.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.String
        ? v.GetString()
        : null;

// Lê uma lista de textos; devolve lista vazia se o campo não existir ou vier null
static List<string> GetStringArray(JsonElement e, string prop) =>
    e.TryGetProperty(prop, out var v) && v.ValueKind == JsonValueKind.Array
        ? v.EnumerateArray()
            .Where(x => x.ValueKind == JsonValueKind.String)
            .Select(x => x.GetString()!)
            .ToList()
        : new List<string>();

// O formato do nosso seed: só o que o Hylian Archive usa
record SeedEntry(
    int Number,
    string Name,
    string Category,
    string? Description,
    List<string> CommonLocations,
    List<string> Drops,
    string? ImageUrl);
