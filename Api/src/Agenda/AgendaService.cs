using System.Globalization;
using System.Text.Json;

namespace Api.Services;


//  Service Agent to use 'HttpClient'
public sealed class AgendaService(IHttpClientFactory _httpClientFactory) : IAgendaService {
  private static readonly CultureInfo _CurrentCulture = new("es-ES"); // input ES "1,23"
  private static readonly double _WaterBalanceIdx = 22.64; // "20L Pot" (30cm diameter * ~28cm height)
  private static readonly Dictionary<string, int> _Months = new(StringComparer.Ordinal)
  {
    { "jan", 1 },
    { "feb", 2 },
    { "mar", 3 },
    { "apr", 4 },
    { "may", 5 },
    { "jun", 6 },
    { "jul", 7 },
    { "aug", 8 },
    { "sep", 9 },
    { "oct", 10 },
    { "nov", 11 },
    { "dec", 12 }
  };

  public async Task<DateOnly[]> WateringPlan(Crop crop, string lat, string lon) {
    // watering month limits
    int seedingMonthInit = _Months.TryGetValue(crop.SeedingInit, out int _SeedingInit) ? _SeedingInit : -1;
    int harvestMonthEnd = _Months.TryGetValue(crop.HarvestEnd, out int _HarvestEnd) ? _HarvestEnd : -1;
    if (seedingMonthInit * harvestMonthEnd < 0) throw new ArgumentException("Error en el rango de la planificación del riego.");

    // watering date limits
    DateOnly seedingInit = new(DateTime.Now.Year, seedingMonthInit, 1); // 10 (oct)
    bool isOverlapTransYear = seedingMonthInit > harvestMonthEnd;
    DateOnly harvestEnd = new(DateTime.Now.Year + (isOverlapTransYear ? 1 : 0), harvestMonthEnd, 28); // 3 (mar)
    int irrigationDayCadence = int.Parse(crop.Irrigation);

    // [ALGOR 1] Update pivot (seeding init date) towards 'harvestEnd' date & set watered day every crop.Irrigation days
    ////

    DateOnly pivot = seedingInit; // cloned as struct <- start irriagtion on 'SeedingInit
    List<DateOnly> wateringDays = [];

    while (pivot <= harvestEnd) {
      wateringDays.Add(pivot);
      pivot = pivot.AddDays(irrigationDayCadence); // inmutable 'AddDays', then update
    }

    // [ALGOR 2] fine-tune the current week using Open Meteo Crop's Evapotranspiration to define 7-natural-day Water Deficit Plan
    ////

    // apply ALGOR 2 to current week only if it is wihtin the planned limits
    DateOnly today = new(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);
    if (today < seedingInit || today > harvestEnd) return [.. wateringDays]; // fallback default [ALGOR 1] planning
    DateOnly currentWeekLastDay = today.AddDays(6);

    double? latitude = ParseDoubleCurrentToInvariant(lat);
    double? longitude = ParseDoubleCurrentToInvariant(lon);

    AgendaWateringDto? weekWateringDto = await GetCurrent7DayIrrigation(Country.ES, latitude, longitude);
    if (weekWateringDto == null || weekWateringDto!.Daily_units.Et0_fao_evapotranspiration != "mm" || weekWateringDto!.Daily_units.Precipitation_sum != "mm")
      return [.. wateringDays]; // fallback default [ALGOR 1] planning

    double[] currentWeekDaysET0 = weekWateringDto.Daily.Et0_fao_evapotranspiration;
    double[] currentWeekDaysRain = weekWateringDto.Daily.Precipitation_sum;

    double? Kc = ParseDoubleCurrentToInvariant(crop.Kc);
    if (Kc == null) return [.. wateringDays]; // fallback default [ALGOR 1] planning

    double[] currentWeekDaysETC = [.. weekWateringDto.Daily.Time
      .Select((_, i) => Math.Round((currentWeekDaysET0[i] * (double)Kc) - currentWeekDaysRain[i], 2))
    ];

    // keep only passed default dates. Recalculate only this 7Days + move the future days forward as default.
    List<DateOnly> prevDays = [.. wateringDays.Where(date => date < today)];

    // start watering when last week irrigation cadence is finished
    DateOnly firstWateringDay = prevDays[^1].AddDays(irrigationDayCadence);
    double waterDeficit = _WaterBalanceIdx;
    List<DateOnly> current7Days = [];

    // multiple water deficit limit may be reached within the same week -> iterate through all current 7 natural days
    int i = weekWateringDto.Daily.Time.IndexOf(firstWateringDay.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
    if (i < 0) return [.. wateringDays]; // fallback default [ALGOR 1] planning

    do {
      if (waterDeficit >= _WaterBalanceIdx) {
        current7Days.Add(today.AddDays(i));
        waterDeficit = currentWeekDaysETC[i]; // restart
      }
      else waterDeficit += currentWeekDaysETC[i]; // acc
      i++;
    } while (i < currentWeekDaysETC.Length);

    DateOnly lastWateredPivot = current7Days[^1].AddDays(irrigationDayCadence);
    List<DateOnly> nextDays = [];

    while (lastWateredPivot <= harvestEnd) {
      nextDays.Add(lastWateredPivot);
      lastWateredPivot = lastWateredPivot.AddDays(irrigationDayCadence); // inmutable 'AddDays', then update
    }

    return [.. prevDays, .. current7Days, .. nextDays];
  }

  //  AUX

  public async Task<AgendaWateringDto?> GetCurrent7DayIrrigation(Country country, double? lat, double? lon) {
    string url = "";
    // timezone 'Europe Berlin'
    if (country == Country.ES) url = FormattableString.Invariant($"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=et0_fao_evapotranspiration,precipitation_sum&timezone=Europe%2FBerlin");
    if (url == "" || lat == null || lon == null) return null;

    // CLIENT 1
    HttpClient clientOpenMeteo = _httpClientFactory.CreateClient();

    try {
      return await clientOpenMeteo.GetFromJsonAsync<AgendaWateringDto>(url, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }
    catch (Exception) {
      throw new TimeoutException("Error en llamada a API de terceros.");
    }
  }

  // Parse both input ES format (41,38) and invariant anglosaxon (41.38) to invariant culture
  private static double? ParseDoubleCurrentToInvariant(string? num) {
    if (string.IsNullOrWhiteSpace(num)) return null;
    if (double.TryParse(num, NumberStyles.Float, _CurrentCulture, out double doubleES)) return doubleES;
    if (double.TryParse(num, NumberStyles.Float, CultureInfo.InvariantCulture, out double doubleEN)) return doubleEN;
    return null;
  }

  // UTILS

  public int GetMonthIdx(string month) {
    if (string.IsNullOrWhiteSpace(month)) throw new ArgumentException("ERROR: el mes no puede ser nulo.");
    string[] months = [.. _Months.Keys];
    if (!months.Contains(month)) throw new ArgumentException("ERROR en el índice del mes.");
    return _Months[month];
  }
}
