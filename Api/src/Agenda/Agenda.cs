
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

[Table("tfm_agendas")]
[PrimaryKey(nameof(Id))]
public class Agenda : Audit {
  public required Guid Id { get; set; } // Guid.CreateVersion7()
  public required string Title { get; set; }
  public required string SeasonStart { get; set; }
  public required string UserId { get; set; } // FK -> 1 User has many Agendas
}

[Table("tfm_tasks")]
[PrimaryKey(nameof(Id))]
public class GardenTask : Audit {
  public required Guid Id { get; set; } // Guid.CreateVersion7()
  public required DateTimeOffset Date { get; set; }
  public required string Action { get; set; } // Enum GardenAction
  public required string AgendaId { get; set; } // FK -> 1 Agenda has many GardenTasks
}
