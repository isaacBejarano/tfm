namespace Api.Dto;

public record CropDataSrc(
  Guid Id,
  string Species,
  string Kc,
  string Clima,
  string DaysToHarvest,
  string Irrigation,
  string SeedingSeason,
  string SeedingInit,
  string SeedingEnd,
  string SeedBed,
  string Thinning,
  string HarvestSeason,
  string HarvestInit,
  string HarvestEnd,
  // Guid GardenTaskId,
  // Vernacular
  string VernacularName,
  string Cultivar
);
