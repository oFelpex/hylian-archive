namespace HylianArchive.Api.Entities;

public class Region
{
    public int Id { get; set; }

    public int GameId { get; set; }
    public Game? Game { get; set; }

    public required string Name { get; set; }
}