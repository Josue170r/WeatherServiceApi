using FluentValidation;
using WeatherServiceApi.Modules.Weather.DTOs;

namespace WeatherServiceApi.Modules.Weather.Validators
{
    public class GetWeatherByCityQueryValidator : AbstractValidator<GetWeatherByCityQuery>
    {
        public GetWeatherByCityQueryValidator()
        {
            RuleFor(x => x.City)
                .NotEmpty()
                .WithMessage("City is required.")
                .MaximumLength(100)
                .WithMessage("City must not exceed 100 characters.");
        }
    }
}
