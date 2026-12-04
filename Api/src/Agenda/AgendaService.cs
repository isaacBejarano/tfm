using System.Text.Json;

namespace Api.Services;


//  Service Agent to use 'HttpClient'
public sealed class AgendaService(IHttpClientFactory _httpClientFactory) : IAgendaService {

  public async Task<AgendaWateringDto?> GetCurrent7DayIrrigation(
    double? lat,
    double? lon,
    Country country
  ) {
    string url = "";
    // timezone 'Europe Berlin'
    if (country == Country.ES) url = FormattableString.Invariant($"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&daily=et0_fao_evapotranspiration,precipitation_sum&timezone=Europe%2FBerlin");
    if (url == "" | lat == null | lon == null) return null;

    // CLIENT 1
    HttpClient clientOpenMeteo = _httpClientFactory.CreateClient();

    try {
      return await clientOpenMeteo.GetFromJsonAsync<AgendaWateringDto>(url, new JsonSerializerOptions(JsonSerializerDefaults.Web));
    }
    catch (Exception) {
      throw;
    }
  }
}
