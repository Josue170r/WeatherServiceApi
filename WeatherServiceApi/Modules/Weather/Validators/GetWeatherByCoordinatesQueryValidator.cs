using FluentValidation;
using WeatherServiceApi.Modules.Weather.DTOs;

namespace WeatherServiceApi.Modules.Weather.Validators
{
    public class GetWeatherByCoordinatesQueryValidator : AbstractValidator<GetWeatherByCoordinatesQuery>
    {
        public GetWeatherByCoordinatesQueryValidator()
        {
            RuleFor(x => x.Latitude)
                .NotNull().WithMessage("Latitude is required.")
                .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.");

            RuleFor(x => x.Longitude)
                .NotNull().WithMessage("Longitude is required.")
                .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.");
        }
    }
}
