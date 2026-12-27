namespace HylianArchive.Api.Entities;

public class EntryDrop
{
    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int MaterialId { get; set; }
    public Entry? Material { get; set; }
}