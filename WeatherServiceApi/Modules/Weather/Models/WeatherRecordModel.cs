using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace WeatherServiceApi.Modules.Weather.Models
{
    public class WeatherRecordModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("latitude")]
        public double Latitude { get; set; }

        [BsonElement("longitude")]
        public double Longitude { get; set; }

        [BsonElement("timezone")]
        public string Timezone { get; set; }

        [BsonElement("query_block_utc")]
        public DateTime QueryBlockUtc { get; set; }

        [BsonElement("temperature")]
        public double Temperature { get; set; }

        [BsonElement("temperature_unit")]
        public string TemperatureUnit { get; set; }

        [BsonElement("wind_speed")]
        public double WindSpeed { get; set; }

        [BsonElement("wind_speed_unit")]
        public string WindSpeedUnit { get; set; }

        [BsonElement("wind_direction")]
        public double WindDirection { get; set; }

        [BsonElement("wind_direction_unit")]
        public string WindDirectionUnit { get; set; }

        [BsonElement("sunrise_utc")]
        public DateTime SunriseUtc { get; set; }

        [BsonElement("retrieved_at_utc")]
        public DateTime RetrievedAtUtc { get; set; }
    }
}