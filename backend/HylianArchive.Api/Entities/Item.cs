namespace HylianArchive.Api.Entities;

public class Item
{
    public int Id { get; set; }
    public required string Name { get; set; }

    public int? EntryId { get; set; }
    public Entry? Entry { get; set; }

    public List<EntryDrop> DroppedBy { get; set; } = [];
}