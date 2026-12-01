namespace Api.Dto;


public record AgendaDto(
    Guid Id,
    DateTimeOffset Created,
    string Name,
    string MunicipalityName,
    string SeedingSeason,
    CropDto[] Crops
);
