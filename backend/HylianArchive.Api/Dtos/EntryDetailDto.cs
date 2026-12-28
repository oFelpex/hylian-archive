namespace HylianArchive.Api.Dtos;

public record EntryDetailDto(
    int Id,
    int Number,
    string Name,
    string Category,
    string Description,
    string? ImgUrl,
    List<string> CommonLocations,
    List<DropDto> Drops,
    List<EntryRefDto> DroppedBy,
    List<MapLocationDto> MapLocations
);
