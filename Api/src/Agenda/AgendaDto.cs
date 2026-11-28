namespace Api.Dto;


public record AgendaDataSrc(
  Guid Id,
  DateTimeOffset Created,
  string Name,
  Guid MunicipalityId,
  string SeedingSeason
);

public record AgendaDto(
    Guid Id,
    DateTimeOffset Created,
    string Name,
    Guid MunicipalityId,
    string SeedingSeason,
    CropDto[] Crops
);
