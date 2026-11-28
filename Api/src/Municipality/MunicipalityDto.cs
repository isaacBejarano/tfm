namespace Api.Dto;

public record MunicipalityDataSrc(
  Guid Id,
  string Name,
  string Clima,
  string[] Seasons
);
