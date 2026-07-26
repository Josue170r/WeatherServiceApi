namespace WeatherServiceApi.Modules.Weather.Exceptions
{
    public class WeatherDatabaseException : Exception
    {
        public WeatherDatabaseException(string message) : base(message) { }

        public WeatherDatabaseException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
