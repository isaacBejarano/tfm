
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

[Table("tfm_agendas")]
[PrimaryKey(nameof(Id))]
public class Agenda : Audit {
  public required Guid Id { get; set; } // Guid.CreateVersion7()
  public required string Name { get; set; }
  public required Guid MunicipalityId { get; set; } // FK -> 1 Municipality in many Agendas
  public required string CropIds { get; set; } // FK -> 1 Crop in any Agenda
  public required Guid UserId { get; set; } // FK -> 1 User has many Agendas
}

// TODO: AGENDA PAYLOAD VALIDATIONS
