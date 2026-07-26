using WeatherServiceApi.Modules.Weather.DTOs;

namespace WeatherServiceApi.Modules.Weather.Services
{
    public interface IOpenMeteoClient
    {
        Task<OpenMeteoForecastResult> GetForecastAsync(double latitude, double longitude);
        Task<OpenMeteoGeocodingCoordinates> GetCoordinatesByCityAsync(string city);
    }
}
