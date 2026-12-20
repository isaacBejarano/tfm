using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/agendas")]
public class AgendaController(
  // DI
  IMunicipalityRepositoryService _municipalityRepoSrv,
  ICropRepositoryService _cropRepoSrv,
  IAgendaRepositoryService _agendaRepoSrv,
  IAgendaService _agendaSrv
  ) : ControllerBase {
  // "20L Pot" (30cm diameter * ~28cm height)
  private static readonly double _WaterBalanceIdx = 22.64;
  private static readonly Dictionary<string, int> _Months = new(StringComparer.Ordinal)
  {
    { "jan", 1 },
    { "feb", 2 },
    { "mar", 3 },
    { "apr", 4 },
    { "may", 5 },
    { "jun", 6 },
    { "jul", 7 },
    { "ago", 8 },
    { "sep", 9 },
    { "oct", 10 },
    { "nov", 11 },
    { "dec", 12 }
  };

  // POST "/agendas"
  [HttpPost]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<object>> AgendaNew([FromBody] AgendaPayload payload) {
    // VALIDATION within 'AgendaPayload'
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    string? loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (loggedUserId == null) {
      var modelErr = new ResponseDto<object>([], "ERROR en el ID de usuario.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    var cropIds = payload.CropIds.Split(",").Distinct().Select(id => new Guid(id)).ToList();
    List<Crop> crops = [.. _cropRepoSrv.ReadAll().Where(crop => cropIds.Contains(crop.Id))];

    if (crops.Count != cropIds.Count) {
      var cropsErr = new ResponseDto<object>([], "ERROR en los ID de cultivos selecionados.");
      return StatusCode(StatusCodes.Status400BadRequest, cropsErr);
    }

    // DB Repo - payload->model
    Agenda model = new() {
      Name = payload.Name,
      SeedingSeason = payload.SeedingSeason,
      UserId = new Guid(loggedUserId),
      MunicipalityId = new Guid(payload.MunicipalityId),
      Crops = crops,
      Id = Guid.CreateVersion7(),
      Created = DateTimeOffset.UtcNow
    };

    // VALIDATE entity
    Agenda? entity = _agendaRepoSrv.Create(model);
    if (entity == null) {
      var modelErr = new ResponseDto<object>([], "ERROR: No se pudo crear la agenda.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    // RES ////
    var dto = new ResponseDto<object>([], "Agenda creada con éxito.");
    return StatusCode(StatusCodes.Status201Created, dto);
  }


  // GET "/agendas"
  [HttpGet]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<AgendaDto>> AgendaList() {
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    string? loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (loggedUserId == null) {
      var modelErr = new ResponseDto<AgendaDto>([], "ERROR en el ID de usuario.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    Municipality[] municipalities = [.. _municipalityRepoSrv.ReadAll()];
    Agenda[] agendas = [.. _agendaRepoSrv.ReadAllByUserId(new Guid(loggedUserId))];
    if (municipalities.Length == 0) {
      var modelErr = new ResponseDto<AgendaDto>([], "");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    if (agendas.Length == 0) {
      var emptyList = new ResponseDto<AgendaDto>([], "");
      return StatusCode(StatusCodes.Status200OK, emptyList);
    }

    // RES
    ////

    // entity -> dto
    AgendaDto[] items = [.. agendas
      .Select(agenda =>
        new AgendaDto(
          Id: agenda.Id,
          Created: agenda.Created,
          Name: agenda.Name,
          MunicipalityName: municipalities.FirstOrDefault(m => m.Id == agenda.MunicipalityId)?.Name ?? ""
      ))
    ];

    // dto
    var dto = new ResponseDto<AgendaDto>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }


  // GET "/agendas/:id"
  [HttpGet("{id:Guid}")]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public async Task<ActionResult<ResponseDto<AgendaViewDto>>> AgendaReadAsync(Guid id) {
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    string? loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (loggedUserId == null) {
      var modelErr = new ResponseDto<AgendaViewDto>([], "ERROR en el ID de usuario.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    Agenda? agenda = _agendaRepoSrv.ReadByUserId(new Guid(loggedUserId), id);
    if (agenda == null) {
      var modelErr = new ResponseDto<AgendaViewDto>([], "ERROR en el ID de aganda.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    // RES
    ////

    CropDto[] _crops = await Task.WhenAll([..agenda.Crops
      .Select(async crop => {
        Vernacular? vernacular = crop.Vernaculars
          .FirstOrDefault(v => v.Species == crop.Species
            && v.VarietyCode.Trim().ToLower().EndsWith("aaa") // defaults to first cultivar in version Beta
            && v.Locale.Equals(Country.ES.GetDisplayName(), StringComparison.CurrentCultureIgnoreCase) // default for version Beta
          );

        var wateringDays = await WateringPlan(_agendaSrv, crop, agenda.Municipality.Lat, agenda.Municipality.Lon);

        return new CropDto(
          Species: crop.Species,
          Clima: crop.Clima,
          // cultivar datasrc
          Id: crop.Id,
          Name: vernacular?.Cultivar ?? "",
          // action: seeding
          SeedingSeason: crop.SeedingSeason,
          SeedingInit: crop.SeedingInit,
          SeedingEnd: crop.SeedingEnd,
          HasSeedBed: crop.HasSeedBed,
          HasThinning: crop.HasThinning,
          // action: harvest
          HarvestSeason: crop.HarvestSeason,
          HarvestInit: crop.HarvestInit,
          HarvestEnd: crop.HarvestEnd,
          DaysToHarvest: crop.DaysToHarvest,
          // action: irrigation
          WateringDays: wateringDays
        );
      })
    ]);


    AgendaViewDto item = new(
      Id: agenda.Id,
      Created: agenda.Created,
      Name: agenda.Name,
      MunicipalityName: agenda.Municipality.Name,
      SeedingSeason: agenda.SeedingSeason ?? "", // all filtered crops should have the same seeson
      Clima: agenda.Crops.FirstOrDefault()?.Clima ?? "", // all filtered crops should have the same clima
      Crops: _crops
    );

    var dto = new ResponseDto<AgendaViewDto>([item], "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }

  // AUX

  private static async Task<DateOnly[]> WateringPlan(IAgendaService agendaSrv, Crop crop, string lat, string lon) {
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

    CultureInfo.CurrentCulture = new CultureInfo("es-ES"); // convert ES "1,23" to decimal anglosaxon (invariant) "1.23"
    double? latitude = double.TryParse(lat, NumberStyles.Float, CultureInfo.CurrentCulture, out double _latitude) ? _latitude : null;
    double? longitude = double.TryParse(lon, NumberStyles.Float, CultureInfo.CurrentCulture, out double _longitude) ? _longitude : null;

    AgendaWateringDto? weekWateringDto = await agendaSrv.GetCurrent7DayIrrigation(latitude, longitude, Country.ES);
    if (weekWateringDto == null | weekWateringDto!.Daily_units.Et0_fao_evapotranspiration != "mm" | weekWateringDto!.Daily_units.Precipitation_sum != "mm")
      return [.. wateringDays]; // fallback default [ALGOR 1] planning

    double[] currentWeekDaysET0 = weekWateringDto.Daily.Et0_fao_evapotranspiration;
    double[] currentWeekDaysRain = weekWateringDto.Daily.Precipitation_sum;
    double? Kc = double.TryParse(crop.Kc, NumberStyles.Float, CultureInfo.CurrentCulture, out double _kc) ? _kc : null;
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


  // DELETE "/agendas/:id"
  [HttpDelete("{id:Guid}")]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<object>> AgendaDelete(Guid id) {
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    string? loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    if (loggedUserId == null) {
      var modelErr = new ResponseDto<object>([], "ERROR en el ID de usuario.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    Agenda? agenda = _agendaRepoSrv.ReadAllByUserId(new Guid(loggedUserId)).FirstOrDefault(agenda => agenda.Id == id);
    if (agenda == null) {
      var modelErr = new ResponseDto<object>([], "ERROR: No se encontró la agenda.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    // ITEMS - DELETION (entity -> bool)
    if (!_agendaRepoSrv.DeleteHard(agenda.Id)) {
      var patchErr = new ResponseDto<object>([], "No se pudo eliminar la agenda.");
      return StatusCode(StatusCodes.Status409Conflict, patchErr);
    }

    // RES ////
    var dto = new ResponseDto<object>([], $"La aganda '{agenda.Name}' fue eliminada con éxito.");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}
