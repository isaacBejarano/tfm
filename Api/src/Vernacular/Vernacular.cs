using System.ComponentModel.DataAnnotations.Schema;
using CsvHelper;

namespace Api.Models;


[Table("tfm_vernaculars")]
public class Vernacular : Audit {
  public required Guid Id { get; set; }
  public required string Species { get; set; }
  public required string VernacularName { get; set; }
  public required string Cultivar { get; set; }
  public required string Locale { get; set; }
  public required string VarietyCode { get; set; }
  public ICollection<Crop> Crops { get; set; } = []; // [*..*] bridge table
}

[CsvRecord]
public partial class CsvVernacular {
  [CsvColumn(Index = 0)]
  public string Species { get; set; } = "";
  [CsvColumn(Index = 1)]
  public string Name { get; set; } = "";
  [CsvColumn(Index = 2)]
  public string Cultivar { get; set; } = "";
  [CsvColumn(Index = 3)]
  public string Locale { get; set; } = "";
  [CsvColumn(Index = 4)]
  public string VarietyCode { get; set; } = "";
}
