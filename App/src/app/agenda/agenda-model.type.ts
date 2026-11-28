type Agenda = {
  id: string;
  created: string;
  // PAYLOAD
  name: string;
  municipalityId: string; // 1 agenda per Municipality
  cropIds: string; // serialized (all share the same season)
  userId: string; // FIXME: [API reads JWT] FK -> 1 user has many agendas
};

// FK Models
////

// depending on clima the same species has diff actions
type Crop = {
  kc: string;
  clima: string;
  // DTO
  species: string;
  // datasrc
  id: string;
  name: string; // cultivar
  // action: seeding
  seedingSeason: string; // RED
  seedingInit: string;
  seedingEnd: string;
  hasSeedBed: boolean; // badge
  hasThinning: boolean; // badge
  // action: harvest
  harvestSeason: string; // GREEN
  harvestInit: string;
  harvestEnd: string;
  daysToHarvest: string;
  // action: irrigation
  irrigation: string; // BLUE
};

type Municipality = {
  country: string;
  lat: string;
  lon: string;
  codeState: string;
  codeCounty: string;
  codeMunicipality: string;
  codeControl?: string;
  // datasrc
  id: string;
  name: string;
  clima: string;
  seasons: string[];
};

type GardenAction = 'irrigation' | 'seeding' | 'harvest'; // FIXME: remove?

export type { Agenda, Crop, GardenAction, Municipality };
