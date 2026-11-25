
using System.ComponentModel.DataAnnotations.Schema;
using CsvHelper;
using Microsoft.EntityFrameworkCore;

namespace Api.Models;

[Table("tfm_municipalities")]
[PrimaryKey(nameof(Id))]
public class Municipality : Audit {
  public required Guid Id { get; set; } // Guid.CreateVersion7()
  public required string Name { get; set; }
  public required string Country { get; set; } // Enum Country ISO 3166-2
  // Weather
  public required string Clima { get; set; } // Enum Clima
  public required string[] Seasons { get; set; } // Enum Season
  // POI
  public required string Lat { get; set; }
  public required string Lon { get; set; }
  // INE
  public required string CodeState { get; set; } // Admin 1 (Enum State)
  public required string CodeCounty { get; set; } // Admin 2
  public required string CodeMunicipality { get; set; } // Admin 3
  public required string? CodeControl { get; set; } = null;
}

// NOTE: "EF Core" uses class props syntax (no fields)

[CsvRecord]
public partial class CsvMunicipality {
  [CsvColumn(Index = 0)]
  public string CodeState { get; set; } = "";
  [CsvColumn(Index = 1)]
  public string CodeCounty { get; set; } = "";
  [CsvColumn(Index = 2)]
  public string CodeMunicipality { get; set; } = "";
  [CsvColumn(Index = 3)]
  public string CodeControl { get; set; } = "";
  [CsvColumn(Index = 4)]
  public string Name { get; set; } = "";
  [CsvColumn(Index = 5)]
  public string Lon { get; set; } = "";
  [CsvColumn(Index = 6)]
  public string Lat { get; set; } = "";
  [CsvColumn(Index = 7)]
  public string Clima { get; set; } = "";
  [CsvColumn(Index = 8)]
  public string Seasons { get; set; } = "";
  [CsvColumn(Index = 9)]
  public string Country { get; set; } = "";
}
