using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace Api.Controllers;


[Route("api/v1/crops")]
[ApiController]
public class CropController(
  // DI
  IVernacularRepositoryService _vernacularRepoSrv,
  ICropRepositoryService _cropRepoSrv
  ) : ControllerBase {
  // GET api/crops
  [HttpPost]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<CropDataSrc>> CropList([FromBody] CropPayload payload) {
    // VALIDATION within 'CropPayload'
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    // CACHE Priority
    ////

    // DB Repo - clone models
    Vernacular[] related = [.. _vernacularRepoSrv.ReadAll()];
    Crop[] crops = [
      .. _cropRepoSrv.ReadAll()
        .Where(c => c.Clima == payload.Clima && c.SeedingSeason == payload.Season)
    ];

    // RES
    ////

    if (crops.Length == 0) {
      var modelErr = new ResponseDto<object>([], "ERROR: No se encontrarons cultivos.");
      return StatusCode(StatusCodes.Status409Conflict, modelErr);
    }

    CropDataSrc[] items = [.. crops.Select(crop => {
      Vernacular? _vernacular = related.FirstOrDefault(vernacular =>
        vernacular.Species == crop.Species && vernacular.Locale == Country.ES.GetDisplayName());

        return new CropDataSrc(Id: crop.Id, Name: _vernacular?.Cultivar ?? "");
    })];

    var dto = new ResponseDto<CropDataSrc>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}

