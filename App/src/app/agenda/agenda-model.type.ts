import { Season } from '@agenda/agenda.enum';

type Agenda = {
  id: string; // guuid
  title: string;
  created: string; // agenda's TODAY Date
  seasonStart: Season; // Season
  userId: string; // FK -> 1 user has many agendas
  gardenTasks: GardenTask[]; // DAPI DTO
};

type GardenTask = {
  id: string; // guuid
  date: Date;
  action: GardenAction;
  agendaId: string; // FK -> 1 agenda has many tasks
  crops: Crop[]; // DAPI DTO
};

type Crop = {
  id: string; // guuid
  species: string;
  vernacular: string; // DTO API Locale
  cultivar: string; // DTO API Locale
  kc: string;
  clima: string;
  daysToHarvest: string;
  waterEvery: string;
  seedingSeason: string;
  seedingInit: string;
  seedingEnd: string;
  seedBed: boolean;
  thinning: boolean;
  harvestSeason: string;
  harvestInit: string;
  harvestEnd: string;

  // FK
  agendaId: string; // FK -> 1 GardenTask has many Crops
};

type GardenAction = 'watering' | 'seeding' | 'harvest';

export type { Agenda, GardenAction, GardenTask };

/*
 * VALIDATIONS TODO:
 */
