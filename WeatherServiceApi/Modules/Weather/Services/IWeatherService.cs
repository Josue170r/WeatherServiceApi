using WeatherServiceApi.Modules.Weather.DTOs;

namespace WeatherServiceApi.Modules.Weather.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponseDto> GetWeatherByCoordinates(double latitude, double longitude);
        Task<WeatherResponseDto> GetWatherByCity(string city);
    }
}
