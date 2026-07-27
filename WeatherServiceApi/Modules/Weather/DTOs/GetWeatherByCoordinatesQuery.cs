namespace WeatherServiceApi.Modules.Weather.DTOs
{
    public class GetWeatherByCoordinatesQuery
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}
