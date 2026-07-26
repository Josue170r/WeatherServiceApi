using System.Text.Json.Serialization;

namespace WeatherServiceApi.Modules.Weather.DTOs
{
    public class OpenMeteoGeocodingResult
    {
        [JsonPropertyName("results")]
        public OpenMeteoGeocodingCoordinates[]? Results { get; set; }
    }
    public class OpenMeteoGeocodingCoordinates
    {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }

}
