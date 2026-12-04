namespace Api.Interfaces;

public interface IAgendaService {
  public Task<AgendaWateringDto?> GetCurrent7DayIrrigation(double? lat, double? lon, Country country);
}
