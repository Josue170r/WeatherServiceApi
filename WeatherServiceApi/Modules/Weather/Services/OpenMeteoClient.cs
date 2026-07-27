using System.Globalization;
using System.Text.Json;
using System.Web;
using WeatherServiceApi.Modules.Weather.DTOs;
using WeatherServiceApi.Modules.Weather.Exceptions;

namespace WeatherServiceApi.Modules.Weather.Services
{
    public class OpenMeteoClient : IOpenMeteoClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _forecastBaseUrl;
        private readonly string _geocodingBaseUrl;
        private readonly ILogger<OpenMeteoClient> _logger;

        public OpenMeteoClient(HttpClient httpClient, IConfiguration configuration, ILogger<OpenMeteoClient> logger)
        {
            _httpClient = httpClient;
            _forecastBaseUrl = configuration["OpenMeteoSettings:ForecastBaseUrl"]!;
            _geocodingBaseUrl = configuration["OpenMeteoSettings:GeocodingBaseUrl"]!;
            _logger = logger;
        }

        public async Task<OpenMeteoForecastResult> GetForecastAsync(double latitude, double longitude)
        {
            var url = $"{_forecastBaseUrl}" +
                $"?latitude={latitude.ToString(CultureInfo.InvariantCulture)}" +
                $"&longitude={longitude.ToString(CultureInfo.InvariantCulture)}" +
                "&daily=sunrise" +
                "&current=temperature_2m,wind_speed_10m,wind_direction_10m" +
                "&timezone=auto";

            var payload = await GetAsync<OpenMeteoForecastResult>(url, "forecast");

            if (payload?.Current is null
                || payload.CurrentUnits is null
                || payload.Daily?.Sunrise is null
                || payload.Daily.Sunrise.Length == 0
                || string.IsNullOrWhiteSpace(payload.Timezone))
            {
                throw new ExternalServiceException("Open-Meteo forecast response was missing expected fields.");
            }

            return payload;
        }

        public async Task<OpenMeteoGeocodingCoordinates> GetCoordinatesByCityAsync(string city)
        {
            var encodedCity = HttpUtility.UrlEncode(city);
            var url = $"{_geocodingBaseUrl}?format=json&name={encodedCity}&count=1";

            var payload = await GetAsync<OpenMeteoGeocodingResult>(url, "geocoding");

            if (payload?.Results is null || payload.Results.Length == 0)
            {
                throw new CityNotFoundException(city);
            }

            return payload.Results[0];
        }

        private async Task<T?> GetAsync<T>(string url, string context)
        {
            HttpResponseMessage response;
            try
            {
                response = await _httpClient.GetAsync(url);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to reach Open-Meteo {Context} service at {Url}", context, url);
                throw new ExternalServiceException($"Failed to reach Open-Meteo {context} service.", ex);
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError(
                    "Open-Meteo {Context} service returned status code {StatusCode} for {Url}",
                    context, (int)response.StatusCode, url);
                throw new ExternalServiceException(
                    $"Open-Meteo {context} service returned an error. Status code: {(int)response.StatusCode}.");
            }

            try
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                return await JsonSerializer.DeserializeAsync<T>(
                    stream,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to parse Open-Meteo {Context} response from {Url}", context, url);
                throw new ExternalServiceException($"Failed to parse Open-Meteo {context} response.", ex);
            }
        }
    }
}