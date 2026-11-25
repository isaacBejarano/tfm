using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace MyApp.Namespace {
  [Route("api/v1/municipalities")]
  [ApiController]
  public class MunicipalityController(
    // DI
    IMunicipalityRepositoryService _municipalityRepoSrv,
    IMemoryCache _cache
  ) : ControllerBase {
    // GET api/municipalities
    [HttpGet]
    [Authorize(Roles = $"{nameof(UserRole.User)}")]
    public ActionResult<ResponseDto<MunicipalityDataSrc>> MunicipalityList() {
      // Authorized 'User' as 'ClaimsPrincipal' inspects its JWT CLAIMS
      ////

      // entity -> dto
      MunicipalityDataSrc[] items = [];

      // CACHE Priority
      ////

      if (_cache.TryGetValue("municipalities", out MunicipalityDataSrc[]? cached) && cached != null) {
        items = cached;
      }
      else {
        // DB Repo
        Municipality[] entities = [.. _municipalityRepoSrv.ReadAll()]; // clone model[]

        // RES
        if (entities.Length > 0) {
          items = [.. entities.Select(municipality =>
            new MunicipalityDataSrc(
              // Id: municipality.Id,
              Name: municipality.Name,
              // Country: municipality.Country,
              Clima: municipality.Clima,
              Seasons: municipality.Seasons,
              Lat: municipality.Lat,
              Lon: municipality.Lon
              // CodeState: municipality.CodeState,
              // CodeCounty: municipality.CodeCounty,
              // CodeMunicipality: municipality.CodeMunicipality,
              // CodeControl: municipality.CodeControl
            )
          )];
        }

        // CACHE it!
        _cache.Set("municipalities", items, new MemoryCacheEntryOptions {
          AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15), // TODO: inc to 24H
          Size = 250 // Logical size (25% of total)
        });
      }

      var dto = new ResponseDto<MunicipalityDataSrc>(items, $"Aceso exitoso a la lista de municipios");
      return StatusCode(StatusCodes.Status200OK, dto);
    }
  }
}
