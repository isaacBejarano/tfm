import { Agenda, Crop, Municipality } from '@agenda/agenda-model.type';

// payloads
type AgendaPayload = Omit<Agenda, 'id' | 'created' | 'userId'>;

// dtos
type CropDto = Omit<Crop, 'id' | 'kc' | 'irrigation'> & { waterDeficit: string };
type AgendaDto = Omit<Agenda, 'cropIds' | 'userId' | 'municipalityId'> & {
  municipalityName: string;
};
type AgendaViewDto = Omit<Agenda, 'cropIds' | 'userId' | 'municipalityId'> & {
  municipalityName: string;
  seedingSeason: string;
  waterBalanceIdx: number;
  clima: string; // Season
  crops: CropDto[];
};

// datasrc
type CropDataSrc = Pick<Crop, 'id' | 'name'>;
type MunicipalityDataSrc = Pick<Municipality, 'id' | 'name' | 'clima' | 'seasons'>;

export type { AgendaDto, AgendaPayload, AgendaViewDto, CropDataSrc, CropDto, MunicipalityDataSrc };
