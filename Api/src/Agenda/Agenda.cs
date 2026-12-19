
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.Models;

[Table("tfm_agendas")]
public class Agenda : Audit {
  public required Guid Id { get; set; }
  public required string Name { get; set; }
  public required string SeedingSeason { get; set; }
  public required Guid UserId { get; set; } // FK -> 1 same User has many Agendas (1-to-many) [1..*]
  public User User { get; set; } = null!; // discovery
  public required Guid MunicipalityId { get; set; } // FK -> 1 same Municipality in many Agendas (1-to-many) [1..*]
  public Municipality Municipality { get; set; } = null!; // discovery
  // [*..*] bridge table
  public ICollection<Crop> Crops { get; set; } = [];
}
