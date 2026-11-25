
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

[Table("tfm_municipalities")]
[PrimaryKey(nameof(Id))]
public class Municipality : Audit {
  public required Guid Id { get; set; } // Guid.CreateVersion7()
  public required string Name { get; set; }
  public required string Country { get; set; } // Country ISO 3166-2
  // Weather
  public required string Clima { get; set; } // Clima
  public required string[] Seasons { get; set; } // TODO: Season deserialize
  // POI
  public required string Lat { get; set; }
  public required string Lon { get; set; }
  // INE
  public required string CodeCounty { get; set; } // Admin 2
  public required string CodeMunicipality { get; set; } // Admin 3
  public required string? CodeControl { get; set; } = null;
  public required string CodeState { get; set; } // Admin 1
}

// NOTE: "EF Core" uses class props syntax (no fields)
