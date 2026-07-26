using AutoMapper;
using WeatherServiceApi.Modules.Weather.DTOs;
using WeatherServiceApi.Modules.Weather.Models;

namespace WeatherServiceApi.Mappers
{
    public class WeatherAutoMapperProfile : Profile
    {
        public WeatherAutoMapperProfile()
        {
            CreateMap<OpenMeteoForecastResult, WeatherRecordModel>()
                .ForMember(dest => dest.Temperature, opt => opt.MapFrom(src => src.Current!.Temperature2m))
                .ForMember(dest => dest.TemperatureUnit, opt => opt.MapFrom(src => src.CurrentUnits!.Temperature2m))
                .ForMember(dest => dest.WindSpeed, opt => opt.MapFrom(src => src.Current!.WindSpeed10m))
                .ForMember(dest => dest.WindSpeedUnit, opt => opt.MapFrom(src => src.CurrentUnits!.WindSpeed10m))
                .ForMember(dest => dest.WindDirection, opt => opt.MapFrom(src => src.Current!.WindDirection10m))
                .ForMember(dest => dest.WindDirectionUnit, opt => opt.MapFrom(src => src.CurrentUnits!.WindDirection10m))
                .ForMember(dest => dest.Timezone, opt => opt.MapFrom(src => src.Timezone))
                .ForMember(dest => dest.SunriseUtc, opt => opt.MapFrom(src =>
                    TimeZoneInfo.ConvertTimeToUtc(
                        DateTime.SpecifyKind(src.Daily!.Sunrise![0], DateTimeKind.Unspecified),
                        TimeZoneInfo.FindSystemTimeZoneById(src.Timezone!))))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.QueryBlockUtc, opt => opt.Ignore())
                .ForMember(dest => dest.RetrievedAtUtc, opt => opt.Ignore());

            CreateMap<WeatherRecordModel, WeatherResponseDto>()
                .ForMember(dest => dest.Sunrise, opt => opt.MapFrom(src =>
                    TimeZoneInfo.ConvertTimeFromUtc(src.SunriseUtc, TimeZoneInfo.FindSystemTimeZoneById(src.Timezone))));
        }
    }
}