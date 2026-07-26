namespace WeatherServiceApi.Modules.Weather.DTOs
{
    public class WeatherResponseDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Timezone { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string TemperatureUnit { get; set; } = "°C";
        public double WindSpeed { get; set; }
        public string WindSpeedUnit { get; set; } = "km/h";
        public double WindDirection { get; set; }
        public string WindDirectionUnit { get; set; } = "°";
        public DateTime Sunrise { get; set; }
    }
}
