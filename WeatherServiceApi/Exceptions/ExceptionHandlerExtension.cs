using FluentValidation;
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
                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();

                    var (statusCode, message) = exception switch
                    {
                        ValidationException validationEx => (StatusCodes.Status400BadRequest, 
                            string.Join(" ", validationEx.Errors.Select(e => e.ErrorMessage))),
                        WeatherRecordNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                        CityNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                        ExternalServiceException => (StatusCodes.Status502BadGateway, exception.Message),
                        KeyNotFoundException => (StatusCodes.Status404NotFound, exception.Message),
                        WeatherDatabaseException => (StatusCodes.Status500InternalServerError, exception.Message),
                        // Unrecognized exceptions may carry internal details (connection strings, stack info)
                        // that must never reach the client — only a generic message is returned here.
                        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred. Please try again later.")
                    };

                    if (statusCode == StatusCodes.Status500InternalServerError)
                    {
                        logger.LogError(exception, "Unhandled exception while processing {Method} {Path}", context.Request.Method, context.Request.Path);
                    }
                    else
                    {
                        logger.LogWarning(exception, "Request {Method} {Path} failed with status {StatusCode}", context.Request.Method, context.Request.Path, statusCode);
                    }

                    context.Response.StatusCode = statusCode;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message,
                        statusCode
                    });
                });
            });
        }
    }
}
