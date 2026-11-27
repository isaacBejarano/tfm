type MunicipalityDataSrc = {
  id: string;
  name: string;
  clima: string;
  seasons: string[];
  lat: string;
  lon: string;
};

type CropDataSrc = {
  id: string; // guuid
  species: string;
  kc: string;
  clima: string;
  daysToHarvest: string;
  irrigation: string;
  seedingSeason: string;
  seedingInit: string;
  seedingEnd: string;
  seedBed: boolean;
  thinning: boolean;
  harvestSeason: string;
  harvestInit: string;
  harvestEnd: string;
  // DTO
  name: string; // 'vernacular'
  cultivar: string;
};

export type { CropDataSrc, MunicipalityDataSrc };
