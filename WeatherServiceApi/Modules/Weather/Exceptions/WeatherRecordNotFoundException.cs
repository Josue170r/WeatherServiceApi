using MongoDB.Bson;

namespace WeatherServiceApi.Modules.Weather.Exceptions
{
    public class WeatherRecordNotFoundException : Exception
    {
        public WeatherRecordNotFoundException(ObjectId id)
            : base($"Weather record with Id '{id}' was not found.") { }
    }
}
