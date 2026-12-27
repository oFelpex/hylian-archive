namespace HylianArchive.Api.Entities;

public class EntryLocation
{
    public int Id { get; set; }

    public int EntryId { get; set; }
    public Entry? Entry { get; set; }

    public int RegionId { get; set; }
    public Region? Region { get; set; }

    public MapLayer Layer { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
}