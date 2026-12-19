using System.ComponentModel.DataAnnotations;

namespace Api.Dto;


public record AgendaPayload(
  [Required(ErrorMessage = "El campo 'Título' es obligatorio.")]
  [MaxLength(50, ErrorMessage = "El campo 'Título' debe tener máximo 50 carácteres.")]
  string Name,

  [Required(ErrorMessage = "El campo 'SeedingSeason' es obligatorio.")]
  string SeedingSeason,

  [Required(ErrorMessage = "El campo 'Municipio' es obligatorio.")]
  string MunicipalityId,

  [Required(ErrorMessage = "El campo 'Cultivos' es obligatorio.")]
  string CropIds // serialized
);
