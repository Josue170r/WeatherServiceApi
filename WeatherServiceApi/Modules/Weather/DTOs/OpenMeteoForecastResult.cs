using System.Text.Json.Serialization;

namespace WeatherServiceApi.Modules.Weather.DTOs
{
    public class OpenMeteoForecastResult
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }

        [JsonPropertyName("timezone")]
        public string? Timezone { get; set; }

        [JsonPropertyName("current")]
        public OpenMeteoCurrent? Current { get; set; }

        [JsonPropertyName("current_units")]
        public OpenMeteoCurrentUnits? CurrentUnits { get; set; }

        [JsonPropertyName("daily")]
        public OpenMeteoDaily? Daily { get; set; }
    }

    public class OpenMeteoCurrent
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature2m { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public double WindSpeed10m { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public double WindDirection10m { get; set; }
    }

    public class OpenMeteoCurrentUnits
    {
        [JsonPropertyName("temperature_2m")]
        public string? Temperature2m { get; set; }

        [JsonPropertyName("wind_speed_10m")]
        public string? WindSpeed10m { get; set; }

        [JsonPropertyName("wind_direction_10m")]
        public string? WindDirection10m { get; set; }
    }

    public class OpenMeteoDaily
    {
        [JsonPropertyName("sunrise")]
        public DateTime[]? Sunrise { get; set; }
    }
}