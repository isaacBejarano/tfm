namespace Api.Utils;

public static class Enums {

  public static readonly Dictionary<Season, string> seasonSerialized = new()
  {
    { Season.Winter, "winter" },
    { Season.Spring, "spring" },
    { Season.Summer, "summer" },
    { Season.Fall, "fall" }
  };

  public static readonly Dictionary<string, Season> seasonDeserialized = new()
  {
    { "winter", Season.Winter },
    { "spring", Season.Spring },
    { "summer",Season.Summer },
    { "fall", Season.Fall }
  };

  public static string CheckSeasonSerialized(string season) {
    if (string.IsNullOrWhiteSpace(season))
      throw new ArgumentException($"Error al convertir la estación '{season}'");

    var seasonNormalized = season.ToLower().Trim();

    return seasonDeserialized.TryGetValue(seasonNormalized, out Season _)
      ? seasonNormalized
      : throw new ArgumentException($"Estación no válida en CSV: '{season}'.");
  }

  public static readonly Dictionary<string, Clima> climaSerialized = new()
  {
    { "BWh", Clima.BWh },
    { "BSh", Clima.BSh },
    { "BSk", Clima.BSk },
    { "Csa", Clima.Csa },
    { "Csb", Clima.Csb },
    { "Cfa", Clima.Cfa },
    { "Cfb", Clima.Cfb }
  };

  public static string CheckClimaSerialized(string clima) {
    var climaNormalized = clima.Trim();

    return climaSerialized.TryGetValue(climaNormalized, out Clima _)
      ? climaNormalized
      : "";
  }

  public static readonly Dictionary<string, Month> monthSerialized = new()
  {
    { "jan", Month.January },
    { "feb", Month.February },
    { "mar", Month.March },
    { "apr", Month.April },
    { "may", Month.May },
    { "jun", Month.June },
    { "jul", Month.July },
    { "aug", Month.August },
    { "sep", Month.September },
    { "oct", Month.October },
    { "nov", Month.November },
    { "dec", Month.December }
  };

  public static string CheckMonthSerialized(string month) {
    if (string.IsNullOrWhiteSpace(month))
      throw new ArgumentException($"Error al convertir el mes '{month}'");

    var monthNormalized = month.ToLower().Trim();

    return monthSerialized.TryGetValue(monthNormalized, out Month _)
      ? monthNormalized
      : throw new ArgumentException($"Clima no válido en CSV: '{month}'.");
  }

  public static readonly Dictionary<string, Country> countryIsoSerialized = new()
  {
    { "es", Country.ES },
  };


  public static string CheckCountryIsoSerialized(string countryIso) {
    if (string.IsNullOrWhiteSpace(countryIso))
      throw new ArgumentException($"Error al convertir el código de país '{countryIso}'");

    var countryIsoNormalized = countryIso.ToLower().Trim();

    return countryIsoSerialized.TryGetValue(countryIsoNormalized, out Country _)
      ? countryIsoNormalized
      : throw new ArgumentException($"Código de país no válido en CSV: '{countryIso}'.");
  }

  public static readonly Dictionary<string, Locale> localeIsoSerialized = new()
  {
    { "es", Locale.ES },
    { "cat", Locale.CAT },
  };

  public static string CheckLocaleIsoSerialized(string localeIso) {
    if (string.IsNullOrWhiteSpace(localeIso))
      throw new ArgumentException($"Error al convertir el locale '{localeIso}'");

    var localeIsoNormalized = localeIso.ToLower().Trim();

    return localeIsoSerialized.TryGetValue(localeIsoNormalized, out Locale _)
      ? localeIsoNormalized
      : throw new ArgumentException($"Código locale no válido en CSV: '{localeIso}'.");
  }

  public static readonly Dictionary<string, Hemisphere> hemisphereSerialized = new()
  {
    { "north", Hemisphere.North },
    { "south", Hemisphere.South },
  };

  public static string CheckHemisphereSerialized(string hemisphere) {
    if (string.IsNullOrWhiteSpace(hemisphere))
      throw new ArgumentException($"Error al convertir el hemisferio '{hemisphere}'");

    var hemisphereNormalized = hemisphere.ToLower().Trim();

    return hemisphereSerialized.TryGetValue(hemisphereNormalized, out Hemisphere _)
      ? hemisphereNormalized
      : throw new ArgumentException($"Código de hemisferio no válido en CSV: '{hemisphere}'.");
  }
}
