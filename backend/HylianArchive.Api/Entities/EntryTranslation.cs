namespace HylianArchive.Api.Entities;

public class EntryTranslation
{
    public int Id { get; set; }

    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public required string Language { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }
}