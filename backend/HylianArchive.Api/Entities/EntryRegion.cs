namespace HylianArchive.Api.Entities;

public class EntryRegion
{
    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int RegionId { get; set; }
    public Region? Region { get; set; }
}