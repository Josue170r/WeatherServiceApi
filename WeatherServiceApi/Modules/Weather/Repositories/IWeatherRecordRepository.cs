using WeatherServiceApi.Modules.Weather.Models;
using WeatherServiceApi.Repositories;

namespace WeatherServiceApi.Modules.Weather.Repositories
{
    public interface IWeatherRecordRepository : IRepository<WeatherRecordModel>
    {
        Task<WeatherRecordModel?> FindByCoordinates(double latitude, double longitude, DateTime queryBlock);
    }
}
