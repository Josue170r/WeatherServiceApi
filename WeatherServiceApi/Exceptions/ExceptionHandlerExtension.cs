using Microsoft.AspNetCore.Diagnostics;
using WeatherServiceApi.Modules.Weather.Exceptions;

namespace WeatherServiceApi.Exceptions
{
    public static class ExceptionHandlerExtension
    {
        public static void UseCustomExceptionHandler(this IApplicationBuilder app)
        {
            app.UseExceptionHandler(error =>
            {
                error.Run(async context =>
                {
                    var exception = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                    context.Response.StatusCode = exception switch
                    {
                        WeatherRecordNotFoundException => StatusCodes.Status404NotFound,
                        CityNotFoundException => StatusCodes.Status404NotFound,
                        ExternalServiceException => StatusCodes.Status502BadGateway,
                        KeyNotFoundException => StatusCodes.Status404NotFound,
                        WeatherDatabaseException => StatusCodes.Status500InternalServerError,
                        _ => StatusCodes.Status500InternalServerError
                    };

                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = exception?.Message,
                        statusCode = context.Response.StatusCode
                    });
                });
            });
        }
    }
}
