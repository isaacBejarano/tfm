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

  // TODO: STEP 1 --> show seed, seedbed, thining, harvest days + future and past


  // action: irrigation
  // cada crop tiene un Kc diferente y un watering default days diff
  // TODO: algoritmo 1
  string WaterDeficit

// TODO: algoritmo 2

// FIXME: al FE sólo envia el WaterDeficit
// FIXME: FE will compute Water Deficitm Tiem to Water
// int Kc, ET0, Precipitation, ETc, WaterDeficit, WateredDates[]
);


