namespace Api.Dto;

// To parse 3rd Party API response, DTO must have the same prop names

public record AgendaWateringDto(
  // double Latitude,
  // double Longitude,
  // string Timezone,
  WeekWateringDto Daily
);

public record WeekWateringDto(
    string[] Time,
    double[] Et0_fao_evapotranspiration,
    double[] Precipitation_sum
);
