using AutoMapper;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using WeatherServiceApi.Mappers;
using WeatherServiceApi.Modules.Weather.DTOs;
using WeatherServiceApi.Modules.Weather.Exceptions;
using WeatherServiceApi.Modules.Weather.Models;
using WeatherServiceApi.Modules.Weather.Repositories;
using WeatherServiceApi.Modules.Weather.Services;

namespace WeatherServiceTest
{
    public class WeatherTest
    {
        private readonly Mock<IOpenMeteoClient> _meteoClientMock;
        private readonly Mock<IWeatherRecordRepository> _repositoryMock;
        private readonly WeatherService _sut;

        public WeatherTest()
        {
            _meteoClientMock = new Mock<IOpenMeteoClient>();
            _repositoryMock = new Mock<IWeatherRecordRepository>();

            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<WeatherAutoMapperProfile>();
            }, NullLoggerFactory.Instance);

            var mapper = config.CreateMapper();

            _sut = new WeatherService(_meteoClientMock.Object, _repositoryMock.Object, mapper, NullLogger<WeatherService>.Instance);
        }

        [Fact]
        public async Task GetWeatherByCoordinates_WhenCacheExists_DoesNotCallExternalApi()
        {
            var cachedRecord = new WeatherRecordModel
            {
                Latitude = 19.43,
                Longitude = -99.13,
                Timezone = "America/Mexico_City",
                Temperature = 20,
                TemperatureUnit = "°C",
                WindSpeed = 10,
                WindSpeedUnit = "km/h",
                WindDirection = 180,
                WindDirectionUnit = "°",
                SunriseUtc = DateTime.UtcNow,
                QueryBlockUtc = DateTime.UtcNow,
                RetrievedAtUtc = DateTime.UtcNow
            };

            _repositoryMock
                .Setup(r => r.FindByCoordinates(19.43, -99.13, It.IsAny<DateTime>()))
                .ReturnsAsync(cachedRecord);

            var result = await _sut.GetWeatherByCoordinates(19.43, -99.13);

            Assert.Equal(20, result.Temperature);
            _meteoClientMock.Verify(c => c.GetForecastAsync(It.IsAny<double>(), It.IsAny<double>()), Times.Never);
        }

        [Fact]
        public async Task GetWeatherByCoordinates_WhenNoCache_CallsExternalApiAndSaves()
        {
            _repositoryMock
                .Setup(r => r.FindByCoordinates(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<DateTime>()))
                .ReturnsAsync((WeatherRecordModel?)null);

            var forecast = new OpenMeteoForecastResult
            {
                Latitude = 19.43,
                Longitude = -99.13,
                Timezone = "America/Mexico_City",
                Current = new OpenMeteoCurrent { Temperature2m = 22, WindSpeed10m = 8, WindDirection10m = 90 },
                CurrentUnits = new OpenMeteoCurrentUnits { Temperature2m = "°C", WindSpeed10m = "km/h", WindDirection10m = "°" },
                Daily = new OpenMeteoDaily { Sunrise = new[] { new DateTime(2026, 7, 26, 6, 10, 0) } }
            };

            _meteoClientMock
                .Setup(c => c.GetForecastAsync(19.43, -99.13))
                .ReturnsAsync(forecast);

            var result = await _sut.GetWeatherByCoordinates(19.43, -99.13);

            Assert.Equal(22, result.Temperature);
            _repositoryMock.Verify(r => r.Save(It.IsAny<WeatherRecordModel>()), Times.Once);
        }

        [Fact]
        public async Task GetWatherByCity_WhenCityNotFound_ThrowsException()
        {
            _meteoClientMock
                .Setup(c => c.GetCoordinatesByCityAsync("CiudadInventada"))
                .ThrowsAsync(new CityNotFoundException("CiudadInventada"));

            await Assert.ThrowsAsync<CityNotFoundException>(
                () => _sut.GetWatherByCity("CiudadInventada"));
        }

        [Fact]
        public async Task GetWeatherByCoordinates_WhenSaveFails_ThrowsWeatherDatabaseException()
        {
            _repositoryMock
                .Setup(r => r.FindByCoordinates(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<DateTime>()))
                .ReturnsAsync((WeatherRecordModel?)null);

            var forecast = new OpenMeteoForecastResult
            {
                Latitude = 19.43,
                Longitude = -99.13,
                Timezone = "America/Mexico_City",
                Current = new OpenMeteoCurrent { Temperature2m = 22, WindSpeed10m = 8, WindDirection10m = 90 },
                CurrentUnits = new OpenMeteoCurrentUnits { Temperature2m = "°C", WindSpeed10m = "km/h", WindDirection10m = "°" },
                Daily = new OpenMeteoDaily { Sunrise = new[] { new DateTime(2026, 7, 26, 6, 10, 0) } }
            };

            _meteoClientMock
                .Setup(c => c.GetForecastAsync(19.43, -99.13))
                .ReturnsAsync(forecast);

            _repositoryMock
                .Setup(r => r.Save(It.IsAny<WeatherRecordModel>()))
                .ThrowsAsync(new WeatherDatabaseException("Failed to save weather record to the database.", new Exception()));

            await Assert.ThrowsAsync<WeatherDatabaseException>(
                () => _sut.GetWeatherByCoordinates(19.43, -99.13));
        }

        [Fact]
        public async Task GetWeatherByCoordinates_WhenSaveConflicts_ReturnsWinningRecord()
        {
            _repositoryMock
                .SetupSequence(r => r.FindByCoordinates(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<DateTime>()))
                .ReturnsAsync((WeatherRecordModel?)null)
                .ReturnsAsync(new WeatherRecordModel
                {
                    Latitude = 19.43,
                    Longitude = -99.13,
                    Timezone = "America/Mexico_City",
                    Temperature = 25,
                    TemperatureUnit = "°C",
                    WindSpeed = 5,
                    WindSpeedUnit = "km/h",
                    WindDirection = 90,
                    WindDirectionUnit = "°",
                    SunriseUtc = DateTime.UtcNow,
                    QueryBlockUtc = DateTime.UtcNow,
                    RetrievedAtUtc = DateTime.UtcNow
                });

            var forecast = new OpenMeteoForecastResult
            {
                Latitude = 19.43,
                Longitude = -99.13,
                Timezone = "America/Mexico_City",
                Current = new OpenMeteoCurrent { Temperature2m = 22, WindSpeed10m = 8, WindDirection10m = 90 },
                CurrentUnits = new OpenMeteoCurrentUnits { Temperature2m = "°C", WindSpeed10m = "km/h", WindDirection10m = "°" },
                Daily = new OpenMeteoDaily { Sunrise = new[] { new DateTime(2026, 7, 26, 6, 10, 0) } }
            };

            _meteoClientMock
                .Setup(c => c.GetForecastAsync(19.43, -99.13))
                .ReturnsAsync(forecast);

            _repositoryMock
                .Setup(r => r.Save(It.IsAny<WeatherRecordModel>()))
                .ThrowsAsync(new DuplicateWeatherRecordException("Duplicate.", new Exception()));

            var result = await _sut.GetWeatherByCoordinates(19.43, -99.13);

            Assert.Equal(25, result.Temperature);
        }
    }
}