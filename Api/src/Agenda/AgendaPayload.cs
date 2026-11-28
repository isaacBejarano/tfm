namespace Api.Dto;


public record AgendaPayload(
  string Name,
  Guid MunicipalityId,
  string CropIds // serialized
);
