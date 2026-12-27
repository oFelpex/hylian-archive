namespace HylianArchive.Api.Entities;

public class Entry
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game? Game { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public int Number { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
    public string? ImgUrl { get; set; }

    public List<EntryRegion> Regions { get; set; } = [];
    public List<EntryLocation> Locations { get; set; } = [];
    public List<EntryTranslation> Translations { get; set; } = [];
    public List<EntryDrop> Drops { get; set; } = [];
}