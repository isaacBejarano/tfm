using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.OpenApi;

namespace Api.Controllers;


[Route("api/v1/crops")]
[ApiController]
public class CropController(
  // DI
  ICropRepositoryService _cropRepoSrv,
  IVernacularRepositoryService _vernacularRepoSrv,
  IMemoryCache _cache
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
          Vernacular? _vernacular = related.FirstOrDefault(r => r.Species == crop.Species && r.Locale == Country.ES.GetDisplayName());

          return new CropDataSrc(
            Id: crop.Id,
            Species : crop.Species,
            Kc : crop.Kc,
            Clima : crop.Clima,
            DaysToHarvest : crop.DaysToHarvest,
            Irrigation : crop.Irrigation,
            SeedingSeason : crop.SeedingSeason,
            SeedingInit : crop.SeedingInit,
            SeedingEnd : crop.SeedingEnd,
            SeedBed : crop.SeedBed,
            Thinning : crop.Thinning,
            HarvestSeason : crop.HarvestSeason,
            HarvestInit : crop.HarvestInit,
            HarvestEnd : crop.HarvestEnd,
            // GardenTaskId : crop.GardenTaskId,
            Name: _vernacular?.VernacularName ?? "",
            Cultivar: _vernacular?.Cultivar ?? ""
          );
        })];
    }


    var dto = new ResponseDto<CropDataSrc>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}

