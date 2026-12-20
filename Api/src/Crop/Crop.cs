
using System.ComponentModel.DataAnnotations.Schema;
using CsvHelper;

namespace Api.Models;


[Table("tfm_crops")]
public class Crop : Audit {
  public required Guid Id { get; set; }
  public required string Kc { get; set; }
  public required string Hemisphere { get; set; }

  // UNIQUE
  public required string Clima { get; set; }
  public required string Species { get; set; }

  // action: seeding
  public required string SeedingSeason { get; set; }
  public required string SeedingInit { get; set; }
  public required string SeedingEnd { get; set; }
  public required bool HasSeedBed { get; set; }
  public required bool HasThinning { get; set; }
  // action: harvest
  public required string HarvestSeason { get; set; }
  public required string HarvestInit { get; set; }
  public required string HarvestEnd { get; set; }
  public required string DaysToHarvest { get; set; }
  // action: irrigation
  public required string Irrigation { get; set; }
  // [*..*] bridge tables
  public ICollection<Vernacular> Vernaculars { get; set; } = [];
  public ICollection<Agenda> Agendas { get; set; } = [];
}

[CsvRecord]
public partial class CsvCrop {
  [CsvColumn(Index = 0)]
  public string Species { get; set; } = "";
  [CsvColumn(Index = 1)]
  public string Kc { get; set; } = "";
  [CsvColumn(Index = 2)]
  public string Clima { get; set; } = "";
  [CsvColumn(Index = 3)]
  public string DaysToHarvest { get; set; } = "";
  [CsvColumn(Index = 4)]
  public string Irrigation { get; set; } = "";
  [CsvColumn(Index = 5)]
  public string SeedingSeason { get; set; } = "";
  [CsvColumn(Index = 6)]
  public string SeedingInit { get; set; } = "";
  [CsvColumn(Index = 7)]
  public string SeedingEnd { get; set; } = "";
  [CsvColumn(Index = 8)]
  public bool HasSeedBed { get; set; } = false;
  [CsvColumn(Index = 9)]
  public bool HasThinning { get; set; } = false;
  [CsvColumn(Index = 10)]
  public string HarvestSeason { get; set; } = "";
  [CsvColumn(Index = 11)]
  public string HarvestInit { get; set; } = "";
  [CsvColumn(Index = 12)]
  public string HarvestEnd { get; set; } = "";
  [CsvColumn(Index = 13)]
  public string Hemisphere { get; set; } = "";
}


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
