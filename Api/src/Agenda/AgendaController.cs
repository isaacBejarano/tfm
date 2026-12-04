using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace Api.Controllers;

[ApiController]
[Route("api/v1/agendas")]
public class AgendaController(
  // DI
  IMunicipalityRepositoryService _municipalityRepoSrv,
  IVernacularRepositoryService _vernacularRepoSrv,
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

    // DB Repo - payload->model
    Agenda model = new() {
      Name = payload.Name,
      MunicipalityId = new Guid(payload.MunicipalityId),
      CropIds = payload.CropIds,
      UserId = new Guid(loggedUserId),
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
    if ((municipalities.Length * agendas.Length) == 0) {
      var modelErr = new ResponseDto<AgendaDto>([], "");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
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

    Municipality[] municipalities = [.. _municipalityRepoSrv.ReadAll()];
    Vernacular[] vernaculars = [.. _vernacularRepoSrv.ReadAll()];
    Crop[] crops = [.. _cropRepoSrv.ReadAll()];
    Agenda? agenda = _agendaRepoSrv.ReadByUserId(new Guid(loggedUserId), id);
    if ((municipalities.Length * vernaculars.Length * crops.Length) == 0 || agenda == null) {
      var modelErr = new ResponseDto<AgendaViewDto>([], "ERROR. No se encontró el recurso.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    Municipality? municipalitty = _municipalityRepoSrv.ReadById(agenda.MunicipalityId);
    if (municipalitty == null) {
      var modelErr = new ResponseDto<AgendaViewDto>([], "ERROR. No se encontró el municipio.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    // RES
    ////

    CropDto[] _crops = await Task.WhenAll([..crops
      .Where(crop => agenda.CropIds.Contains(crop.Id.ToString()))
      .Select(async crop =>
        new CropDto(
          Species: crop.Species,
          // cultivar datarc
          Id: crop.Id,
          Name: vernaculars.FirstOrDefault(v => v.Species == crop.Species && v.Locale == Country.ES.GetDisplayName())?.Cultivar ?? "",
          Clima: crop.Clima,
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
          WateringDays: await WateringPlanDefault(_agendaSrv, crop, municipalitty.Lat, municipalitty.Lon)
        )
      )
    ]);


    AgendaViewDto item = new(
      Id: agenda.Id,
      Created: agenda.Created,
      Name: agenda.Name,
      MunicipalityName: municipalities.FirstOrDefault(m => m.Id == agenda.MunicipalityId)?.Name ?? "",
      SeedingSeason: _crops.FirstOrDefault()?.SeedingSeason ?? "", // all filtered crops should have the same seeson
      Clima: _crops.FirstOrDefault()?.Clima ?? "", // all filtered crops should have the same seeson
      Crops: _crops
    );

    var dto = new ResponseDto<AgendaViewDto>([item], "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }

  // AUX

  // Algor 1 - default
  private static async Task<DateTimeOffset[]> WateringPlanDefault(IAgendaService agendaSrv, Crop crop, string lat, string lon) {
    // watering month limits
    int seedingMonthInit = _Months.TryGetValue(crop.SeedingInit, out int _SeedingInit) ? _SeedingInit : -1;
    int harvestMonthEnd = _Months.TryGetValue(crop.HarvestEnd, out int _HarvestEnd) ? _HarvestEnd : -1;
    if (seedingMonthInit * harvestMonthEnd < 0) throw new ArgumentException("Error en el cálculo de la planificación del riego.");

    // watering date limits
    DateTime pivot = new(DateTime.Now.Year, seedingMonthInit, 1); // 10
    bool isOverlapTransYear = seedingMonthInit > harvestMonthEnd;
    DateTime harvestEnd = new(DateTime.Now.Year + (isOverlapTransYear ? 1 : 0), harvestMonthEnd, 28); // 3
    int irrigationLapseDays = int.Parse(crop.Irrigation);

    // [ALGOR 1] Update pivot (seeding init date) towards 'harvestEnd' date & set watered day every crop.Irrigation days
    ////

    List<DateTimeOffset> wateringDays = [];
    while (pivot <= harvestEnd) {
      wateringDays.Add(pivot); // start irriagtion on 'SeedingInit'
      pivot = pivot.AddDays(irrigationLapseDays); // inmutable pivot move; then update
    }

    // [ALGOR 2] fine-tune the current week using Open Meteo Crop's Evapotranspiration to define 7-natural-day Water Deficit Plan
    ////

    // e.g. convert "1,23" to decimal anglosaxon (invariant) 1.23
    CultureInfo.CurrentCulture = new CultureInfo("es-ES");
    double? latitude = double.TryParse($"-{lat}", NumberStyles.Float, CultureInfo.CurrentCulture, out double _latitude) ? _latitude : null;
    double? longitude = double.TryParse(lon, NumberStyles.Float, CultureInfo.CurrentCulture, out double _longitude) ? _longitude : null;
    AgendaWateringDto? weekWateringDto = await agendaSrv.GetCurrent7DayIrrigation(latitude, longitude, Country.ES);

    if (weekWateringDto == null) return [.. wateringDays]; // use default [ALGOR 1] planning


    // TODO: test negative POI, to see if still parses as  Foat
    var today = DateTimeOffset.UtcNow.Date;

    // var json = [];
    // string jsonString = "{ ... json ... }";
    // AgendaWateringDto? weatherData = JsonSerializer.Deserialize<AgendaWateringDto>(jsonString);

    return [.. wateringDays];
  }

  // FIXME: ALGOR 2 - fine tuning current week
  private static double WaterDailyDeficit(string everyEachDays) {
    return _WaterBalanceIdx / int.Parse(everyEachDays);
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
