import { Agenda, Crop, Municipality } from '@agenda/agenda-model.type';

// Payloads

type AgendaPayload = Omit<Agenda, 'id' | 'created' | 'userId'>;

// DTO

type AgendaDto = Omit<Agenda, 'cropIds' | 'userId'> & {
  seedingSeason: string;
  crops: CropDto[];
};

type CropDto = Omit<Crop, 'id' | 'kc' | 'clima'>;

// datasrc

type AgendaDataSrc = Omit<AgendaDto, 'crops'>;

type CropDataSrc = Pick<Crop, 'id' | 'name'>;

type MunicipalityDataSrc = Pick<Municipality, 'id' | 'name' | 'clima' | 'seasons'>;

export type { AgendaDataSrc, AgendaDto, AgendaPayload, CropDataSrc, MunicipalityDataSrc };
