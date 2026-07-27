namespace WeatherServiceApi.Modules.Weather.Exceptions
{
    public class DuplicateWeatherRecordException : Exception
    {
        public DuplicateWeatherRecordException(string message, Exception innerException)
            : base(message, innerException) { }
    }
}
