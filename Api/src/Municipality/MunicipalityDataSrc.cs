namespace Api.Dto;

public record MunicipalityDataSrc(
  // Guid Id,
  string Name,
  // string Country,
  // Weather
  string Clima,
  string[] Seasons,
  // POI
  string Lat,
  string Lon
// INE
// string CodeState,
// string CodeCounty,
// string CodeMunicipality,
// string? CodeControl = null
);
