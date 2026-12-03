namespace Api.Dto;


public record CropDataSrc(
  Guid Id,
  string Name
);

public record CropDto(
  string Species,
  // cultivar datarc
  Guid Id,
  string Name,
  string Clima,
  // action: seeding
  string SeedingSeason,
  string SeedingInit,
  string SeedingEnd,
  bool HasSeedBed,
  bool HasThinning,
  // action: harvest
  string HarvestSeason,
  string HarvestInit,
  string HarvestEnd,
  string DaysToHarvest,
  // action: irrigation
  DateTimeOffset[] WateringDays
);


