using AutoMapper;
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
        private readonly IMapper _mapper;

        public WeatherController(IWeatherService weatherService, IMapper mapper)
        {
            _weatherService = weatherService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<WeatherResponseDto>> GetByCoordinates(
            [FromQuery] double latitude,
            [FromQuery] double longitude)
        {
            var forecast = await _weatherService.GetWeatherByCoordinates(latitude, longitude);
            return Ok(forecast);
        }

        [HttpGet("city")]
        public async Task<ActionResult<WeatherResponseDto>> GetByCity(
            [FromQuery] string city)
        {
            var forecast = await _weatherService.GetWatherByCity(city);
            return Ok(forecast);
        }
    }
}
