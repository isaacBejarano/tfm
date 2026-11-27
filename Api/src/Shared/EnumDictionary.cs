namespace Api.Dictionaries;

public static class EnumDictionary {
  // ES

  public static readonly Dictionary<StateES, (string Code, string Name)> stateES = new()
  {
    { StateES.Andalucia, new("01", "Andalucía") },
    { StateES.Aragon,    new("02", "Aragón") },
    { StateES.Asturias,  new("03", "Principado de Asturias") },
    { StateES.Balears,   new("04", "Illes Balears") },
    { StateES.Canarias,  new("05", "Canarias") },
    { StateES.Cantabria, new("06", "Cantabria") },
    { StateES.Leon,      new("07", "Castilla y León") },
    { StateES.Mancha,    new("08", "Castilla - La Mancha") },
    { StateES.Catalunya, new("09", "Catalunya") },
    { StateES.Valencia,  new("10", "Comunitat Valenciana") },
    { StateES.Extremadura, new("11", "Extremadura") },
    { StateES.Galicia,   new("12", "Galicia") },
    { StateES.Madrid,    new("13", "Comunidad de Madrid") },
    { StateES.Murcia,    new("14", "Región de Murcia") },
    { StateES.Navarra,   new("15", "Comunidad Foral de Navarra") },
    { StateES.Euskadi,   new("16", "País Vasco") },
    { StateES.Rioja,     new("17", "La Rioja") },
    { StateES.Ceuta,     new("18", "Ceuta") },
    { StateES.Melilla,   new("19", "Melilla") }
    };

  public static readonly Dictionary<GardenAction, string> actionES = new()
  {
    { GardenAction.Seeding, "Siembra" },
    { GardenAction.Irrigation, "Riego" },
    { GardenAction.Harvest, "Cosecha" },
  };

  // EN

  public static readonly Dictionary<Season, string> seasonEN = new()
  {
    { Season.Winter, "winter" },
    { Season.Spring, "spring" },
    { Season.Summer, "summer" },
    { Season.Fall, "fall" }
  };

}
