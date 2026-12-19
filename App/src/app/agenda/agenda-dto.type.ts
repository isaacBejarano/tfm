import { Agenda } from '@agenda/agenda-model.type';

// payloads
type AgendaPayload = Omit<Agenda, 'id' | 'created' | 'userId'> & { seedingSeason: string };

// dtos
type CropDto = {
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
  wateringDays: string[]; // BLUE
};

type AgendaDto = Omit<Agenda, 'cropIds' | 'userId' | 'municipalityId'> & {
  municipalityName: string;
};
type AgendaViewDto = Omit<Agenda, 'cropIds' | 'userId' | 'municipalityId'> & {
  municipalityName: string;
  seedingSeason: string;
  clima: string; // Season
  crops: CropDto[];
};

// datasrc
type CropDataSrc = Pick<CropDto, 'id' | 'name'>;
type MunicipalityDataSrc = {
  id: string;
  name: string;
  clima: string;
  seasons: string[];
};

export type { AgendaDto, AgendaPayload, AgendaViewDto, CropDataSrc, CropDto, MunicipalityDataSrc };
