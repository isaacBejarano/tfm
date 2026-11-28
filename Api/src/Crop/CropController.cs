using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;

namespace Api.Controllers;


[Route("api/v1/crops")]
[ApiController]
public class CropController(
  // DI
  ICropRepositoryService _cropRepoSrv,
  IVernacularRepositoryService _vernacularRepoSrv
  ) : ControllerBase {
  // GET api/crops
  [HttpPost]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<CropDataSrc>> CropList([FromBody] CropPayload payload) {
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    // Validation built-in CropPayload
    ////

    // entity -> dto
    CropDataSrc[] items = [];

    // CACHE Priority
    ////

    // DB Repo - clone models
    Crop[] entities = [
      .. _cropRepoSrv.ReadAll()
        .Where(c => c.Clima == payload.Clima && c.SeedingSeason == payload.Season)
    ];
    Vernacular[] related = [.. _vernacularRepoSrv.ReadAll()];

    // RES
    if (entities.Length > 0) {
      items = [.. entities.Select(crop => {
          Vernacular? _vernacular = related.FirstOrDefault(vernacular =>
            vernacular.Species == crop.Species && vernacular.Locale == Country.ES.GetDisplayName());

          return new CropDataSrc(Id: crop.Id, Name: _vernacular?.Cultivar ?? "");
        })];
    }


    var dto = new ResponseDto<CropDataSrc>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}

