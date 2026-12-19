type Agenda = {
  id: string;
  created: string;
  userId: string; // [API reads JWT] FK -> 1 user has many agendas
  // PAYLOAD
  name: string;
  municipalityId: string;
  cropIds: string; // serialized (all share the same season)
};

type GardenAction = 'irrigation' | 'seeding' | 'harvest' | 'seedbed' | 'thinning';
type GardenIcon = '💧' | '🌱' | '🚜' | '☘' | '✂';

export type { Agenda, GardenAction, GardenIcon };
