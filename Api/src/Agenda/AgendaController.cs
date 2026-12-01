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
  IVernacularRepositoryService _vernacularRepoSrv,
  ICropRepositoryService _cropRepoSrv,
  IAgendaRepositoryService _agendaRepoSrv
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
      var modelErr = new ResponseDto<object>([], "ERROR: No se encontró el usuario.");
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
      var modelErr = new ResponseDto<object>([], "ERROR: No se encontró el usuario.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    Municipality[] municipalities = [.. _municipalityRepoSrv.ReadAll()];
    Vernacular[] vernaculars = [.. _vernacularRepoSrv.ReadAll()];
    Crop[] crops = [.. _cropRepoSrv.ReadAll()];
    Agenda[] agendas = [.. _agendaRepoSrv.ReadAllByUserId(new Guid(loggedUserId))];


    // RES
    ////

    // entity -> dto
    AgendaDto[] items = [];

    if (agendas.Length > 0 && crops.Length > 0) {
      items = [.. agendas.Select(agenda => {
        CropDto[] _crops = [..crops
          .Where(crop => agenda.CropIds.Contains(crop.Id.ToString()))
          .Select(crop  =>
            new CropDto(
              Species: crop.Species,
              // cultivar datarc
              Id: crop.Id,
              Name: vernaculars.FirstOrDefault(v => v.Species == crop.Species && v.Locale == Country.ES.GetDisplayName())?.Cultivar ?? "",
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
              Irrigation :crop.Irrigation
            )
          )
        ];

        return new AgendaDto(
          Id: agenda.Id,
          Created: agenda.Created,
          Name: agenda.Name,
          MunicipalityName: municipalities.FirstOrDefault(m => m.Id == agenda.MunicipalityId)?.Name ?? "",
          SeedingSeason: _crops.FirstOrDefault()?.SeedingSeason ?? "", // all filtered crops have the same seeson
          Crops: _crops
        );
      }
      )];
    }

    // dto
    var dto = new ResponseDto<AgendaDto>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }


  // TODO: GET "/agendas/:id"
  // [HttpGet("{id:Guid}")]
  // [Authorize(Roles = $"{nameof(UserRole.User)}")]
  // [Authorize(Roles = $"{nameof(UserRole.Admin)}, {nameof(UserRole.Super)}, {nameof(UserRole.User)}")]
  // public ActionResult<ResponseDto<UserDto>> AgendaRead(Guid id) {
  //   // VALIDATION within 'id:Guid'
  //   ////

  //   // DB Repo
  //   ////

  //   // TODO: refactor - exctract Role VALIDATIONS into a Profile SRV?

  //   // path var -> entity
  //   User? targetUser = _userRepoSrv.ReadById(id);
  //   if (targetUser == null) {
  //     var entityErr = new ResponseDto<UserDto>([], "Usuario no encontrado.");
  //     return StatusCode(StatusCodes.Status404NotFound, entityErr);
  //   }

  //   // VALIDATE BY ROLE -> authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
  //   ////

  //   string loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
  //   ResponseDto<UserDto>? resErr = null;

  //   // Role 'User'  can READ ONLY itself
  //   // Role 'Admin' can READ itself + rol 'User'
  //   // Role 'Super' can READ ALL roles (there's only 1 'Super')
  //   if (User.IsInRole(nameof(UserRole.User)) && loggedUserId != targetUser.Id.ToString())
  //     resErr = new ResponseDto<UserDto>([], $"El usuario con rol '{nameof(UserRole.User)}' sólo puede acceder a su propio perfil.");
  //   else if (User.IsInRole(nameof(UserRole.Admin)) && loggedUserId != targetUser.Id.ToString() && !targetUser.Roles.Contains(nameof(UserRole.User)))
  //     resErr = new ResponseDto<UserDto>([], $"El usuario con rol '{nameof(UserRole.Admin)}' sólo puede acceder a su propio perfil o perfiles de rol '{nameof(UserRole.User)}'.");

  //   if (resErr != null) return StatusCode(StatusCodes.Status403Forbidden, resErr);

  //   // ITEMS - READ
  //   ////

  //   // entity -> dto
  //   UserDto[] items = [
  //     new (
  //       Id: targetUser.Id,
  //       AgendaIds: [Guid.Empty],
  //       Email: targetUser.Email,
  //       Roles: targetUser.Roles,
  //       Name: targetUser.Name
  //     )
  //   ];

  //   // RES
  //   ////

  //   // dto
  //   var dto = new ResponseDto<UserDto>(items, "");
  //   return StatusCode(StatusCodes.Status200OK, dto);
  // }


  // TODO: DELETE "/agendas/:id"
  // [HttpDelete("{id:Guid}")]
  // [Authorize(Roles = $"{nameof(UserRole.User)}")]
  // [Authorize(Roles = $"{nameof(UserRole.Admin)}, {nameof(UserRole.Super)}, {nameof(UserRole.User)}")]
  // public ActionResult<ResponseDto<object>> AgendaDelete(Guid id) {
  //   // VALIDATION within 'id:Guid'
  //   ////

  //   // DB Repo
  //   ////

  //   // TODO: refactor - exctract Role VALIDATIONS into a Profile SRV?

  //   // path var -> entity
  //   User? targetUser = _userRepoSrv.ReadById(id);
  //   if (targetUser == null) {
  //     var entityErr = new ResponseDto<UserDto>([], "Usuario no encontrado.");
  //     return StatusCode(StatusCodes.Status404NotFound, entityErr);
  //   }

  //   // VALIDATE BY ROLE -> authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
  //   ////

  //   string loggedUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "";
  //   ResponseDto<UserDto>? resErr = null;

  //   // Role 'User'  can DELETE ONLY itself
  //   // Role 'Admin' can DELETE ONLY role 'User'
  //   // Role 'Super' can DELETE ONLY role 'User'
  //   if (User.IsInRole(nameof(UserRole.User))
  //     && loggedUserId != targetUser.Id.ToString()) {
  //     resErr = new ResponseDto<UserDto>([], $"El usuario con rol '{nameof(UserRole.User)}' sólo puede eliminar su propio perfil.");
  //   }
  //   else if ((User.IsInRole(nameof(UserRole.Admin)) || User.IsInRole(nameof(UserRole.Super)))
  //     && !targetUser.Roles.Contains(nameof(UserRole.User))) {
  //     resErr = new ResponseDto<UserDto>([], $"El usuario con rol '{nameof(UserRole.Admin)}' o '{nameof(UserRole.Super)}' sólo puede eliminar perfiles de rol '{nameof(UserRole.User)}'.");
  //   }

  //   if (resErr != null) return StatusCode(StatusCodes.Status403Forbidden, resErr);

  //   // ITEMS - DELETION
  //   ////

  //   // entity -> bool
  //   if (!_userRepoSrv.DeleteHard(targetUser.Id)) {
  //     var patchErr = new ResponseDto<UserDto>([], "No se pudo eliminar el usuario.");
  //     return StatusCode(StatusCodes.Status409Conflict, patchErr);
  //   }

  //   // RES
  //   ////

  //   // dto
  //   var dto = new ResponseDto<UserDto>([], $"El usuario '{targetUser.Name}' fue eliminado con éxito.");
  //   return StatusCode(StatusCodes.Status200OK, dto);
  // }
}
