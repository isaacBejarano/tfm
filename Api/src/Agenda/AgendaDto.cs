namespace Api.Dto;


public record AgendaDto(
    Guid Id,
    DateTimeOffset Created,
    string Name,
    string MunicipalityName
);

public record AgendaViewDto(
    Guid Id,
    DateTimeOffset Created,
    string Name,
    string MunicipalityName,
    double WaterBalanceIdx,
    string SeedingSeason,
    string Clima, // Clima
    CropDto[] Crops
);
