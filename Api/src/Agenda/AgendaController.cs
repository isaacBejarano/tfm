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

    // FIXME:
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

        var wateringDays = await _agendaSrv.WateringPlan(crop, agenda.Municipality.Lat, agenda.Municipality.Lon);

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
