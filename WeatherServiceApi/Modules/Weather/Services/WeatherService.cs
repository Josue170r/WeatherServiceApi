using AutoMapper;
using WeatherServiceApi.Modules.Weather.DTOs;
using WeatherServiceApi.Modules.Weather.Models;
using WeatherServiceApi.Modules.Weather.Repositories;

namespace WeatherServiceApi.Modules.Weather.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IOpenMeteoClient _meteoClient;
        private readonly IWeatherRecordRepository _weatherRecordRepository;
        private readonly IMapper _mapper;

        public WeatherService(
            IOpenMeteoClient meteoClient,
            IWeatherRecordRepository weatherRecordRepository,
            IMapper mapper)
        {
            _meteoClient = meteoClient;
            _weatherRecordRepository = weatherRecordRepository;
            _mapper = mapper;
        }

        public async Task<WeatherResponseDto> GetWeatherByCoordinates(double latitude, double longitude)
        {
            return await GetOrCreateForecast(latitude, longitude);
        }

        public async Task<WeatherResponseDto> GetWatherByCity(string city)
        {
            var coordinates = await _meteoClient.GetCoordinatesByCityAsync(city);
            return await GetOrCreateForecast(coordinates.Latitude, coordinates.Longitude);
        }

        private async Task<WeatherResponseDto> GetOrCreateForecast(double latitude, double longitude)
        {
            var now = DateTime.UtcNow;
            var queryBlock = new DateTime(now.Year, now.Month, now.Day, now.Hour, (now.Minute / 15) * 15, 0, DateTimeKind.Utc);

            var existingRecord = await _weatherRecordRepository.FindByCoordinates(latitude, longitude, queryBlock);
            if (existingRecord is not null)
            {
                return _mapper.Map<WeatherResponseDto>(existingRecord);
            }

            var forecast = await _meteoClient.GetForecastAsync(latitude, longitude);

            var newRecord = _mapper.Map<WeatherRecordModel>(forecast);
            newRecord.QueryBlockUtc = queryBlock;
            newRecord.Latitude = latitude;
            newRecord.Longitude = longitude;
            newRecord.RetrievedAtUtc = now;

            await _weatherRecordRepository.Save(newRecord);

            return _mapper.Map<WeatherResponseDto>(newRecord);
        }
    }
}