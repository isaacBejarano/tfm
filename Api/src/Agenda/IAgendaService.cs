namespace Api.Interfaces;

public interface IAgendaService {
  public Task<AgendaWateringDto?> GetCurrent7DayIrrigation(Country country, double? lat, double? lon);
  public Task<DateOnly[]> WateringPlan(Crop crop, string lat, string lon);
  public int GetMonthIdx(string month);
}
