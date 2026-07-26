namespace WeatherServiceApi.Modules.Weather.Exceptions
{
    public class CityNotFoundException : Exception
    {
        public CityNotFoundException(string city)
            : base($"Could not resolve city '{city}' to coordinates.") { }
    }
}
