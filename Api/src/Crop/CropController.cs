using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Api.Controllers;


[Route("api/v1/crops")]
[ApiController]
public class CropController(
  // DI
  ICropRepositoryService _cropRepoSrv,
  IMemoryCache _cache
  ) : ControllerBase {
  // GET api/crops
  [HttpGet]
  [Authorize(Roles = $"{nameof(UserRole.User)}")]
  public ActionResult<ResponseDto<CropDataSrc>> CropList() {
    // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
    ////

    // entity -> dto
    CropDataSrc[] items = [];

    // CACHE Priority
    ////

    if (_cache.TryGetValue("crops", out CropDataSrc[]? cached) && cached != null) {
      items = cached;
    }
    else {
      // DB Repo
      Crop[] entities = [.. _cropRepoSrv.ReadAll()]; // clone model[]

      // RES
      if (entities.Length > 0) {
        items = [.. entities.Select(crop =>
            new CropDataSrc(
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
              // Vernacula.Speciesr
              VernacularName : crop.Species,
              Cultivar : crop.Species
            )
          )];
      }

      // CACHE it!
      _cache.Set("crops", items, new MemoryCacheEntryOptions {
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15), // TODO: inc to 24H
        Size = 250 // Logical size (25% of total)
      });
    }

    var dto = new ResponseDto<CropDataSrc>(items, "");
    return StatusCode(StatusCodes.Status200OK, dto);
  }
}

