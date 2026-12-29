using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace Api.Controllers;


[Route("api/v1/crops")]
[ApiController]
public class CropController(
  // DI
  ICropRepositoryService _cropRepoSrv,
  IAgendaService _agendaSrv
  ) : ControllerBase {

  // POST api/crops
  [HttpPost]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<CropDataSrc>> CropList([FromBody] CropPayload payload) {
    // VALIDATION within 'CropPayload'
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    int currentMonthIdx = DateTime.Now.Month;

    // DB Repo - clone models
    Crop[] crops = [
      .. _cropRepoSrv.ReadAll()
        .Where(c => c.Clima == payload.Clima
          && currentMonthIdx >= _agendaSrv.GetMonthIdx(c.SeedingInit)
          && currentMonthIdx <= _agendaSrv.GetMonthIdx(c.SeedingEnd)
        )
    ];


    // RES
    ////

    CropDataSrc[] items = []; // FE snackbar "no corps for municipality"

    if (crops.Length > 0) {
      items = [.. crops.Select(crop => {
        // By default, retriev ethe first cultivar name (VarietyCode affixed '-aaa')
        Vernacular? vernacular = crop.Vernaculars
          .FirstOrDefault(v =>
            v.Species == crop.Species
            && v.VarietyCode.Trim().ToLower().EndsWith("aaa")
            && v.Locale.Equals(Country.ES.GetDisplayName(), StringComparison.CurrentCultureIgnoreCase)
          );
        return new CropDataSrc(Id: crop.Id, Name: vernacular?.Cultivar ?? "");
    })];
    }

    var dto = new ResponseDto<CropDataSrc>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}

