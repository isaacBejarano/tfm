namespace Api.Dto;

// To parse 3rd Party API response, DTO must have the same prop names

public record AgendaWateringDto(
  WeekWateringDto Daily,
  DailyUnits Daily_units
);

public record WeekWateringDto(
    string[] Time,
    double[] Et0_fao_evapotranspiration,
    double[] Precipitation_sum
);

public record DailyUnits(
  string Et0_fao_evapotranspiration,
  string Precipitation_sum
);
