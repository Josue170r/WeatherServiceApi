using AutoMapper;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WeatherServiceApi.Modules.Weather.DTOs;
using WeatherServiceApi.Modules.Weather.Services;

namespace WeatherServiceApi.Modules.Weather.Controllers
{
    [Route("api/weather")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private readonly IWeatherService _weatherService;
        private readonly IValidator<GetWeatherByCoordinatesQuery> _coordinatesValidator;
        private readonly IValidator<GetWeatherByCityQuery> _cityValidator;

        public WeatherController(
            IWeatherService weatherService,
            IMapper mapper,
            IValidator<GetWeatherByCoordinatesQuery> coordinatesValidator,
            IValidator<GetWeatherByCityQuery> cityValidator)
        {
            _weatherService = weatherService;
            _coordinatesValidator = coordinatesValidator;
            _cityValidator = cityValidator;
        }

        [HttpGet]
        public async Task<ActionResult<WeatherResponseDto>> GetByCoordinates(
            [FromQuery] GetWeatherByCoordinatesQuery query)
        {
            await _coordinatesValidator.ValidateAndThrowAsync(query);
            var forecast = await _weatherService.GetWeatherByCoordinates(query.Latitude!.Value, query.Longitude!.Value);
            return Ok(forecast);
        }

        [HttpGet("city")]
        public async Task<ActionResult<WeatherResponseDto>> GetByCity(
            [FromQuery] GetWeatherByCityQuery query)
        {
            
            await _cityValidator.ValidateAndThrowAsync(query);
            var forecast = await _weatherService.GetWatherByCity(query.City);
            return Ok(forecast);
        }
    }
}
