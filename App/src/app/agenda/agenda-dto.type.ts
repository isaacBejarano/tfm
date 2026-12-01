import { Agenda, Crop, Municipality } from '@agenda/agenda-model.type';

// payloads
type AgendaPayload = Omit<Agenda, 'id' | 'created' | 'userId'>;

// dtos
type CropDto = Omit<Crop, 'id' | 'kc' | 'clima'>;
type AgendaDto = Omit<Agenda, 'cropIds' | 'userId' | 'municipalityId'> & {
  municipalityName: string;
  seedingSeason: string;
  crops: CropDto[];
};

// datasrc
type CropDataSrc = Pick<Crop, 'id' | 'name'>;
type MunicipalityDataSrc = Pick<Municipality, 'id' | 'name' | 'clima' | 'seasons'>;

export type { AgendaDto, AgendaPayload, CropDataSrc, CropDto, MunicipalityDataSrc };
