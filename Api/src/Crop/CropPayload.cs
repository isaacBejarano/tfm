using System.ComponentModel.DataAnnotations;

namespace Api.Payloads;

// PAYLOAD & VALIDATION
////

public record CropPayload(
  [Required(ErrorMessage = "El campo 'Clima' es obligatorio.")]
  string Clima, // Enum Season

  [Required(ErrorMessage = "El campo 'Season' es obligatorio.")]
  string Season // Enum Season
);
