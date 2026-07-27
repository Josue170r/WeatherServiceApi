using FluentValidation;
using MongoDB.Driver;
using WeatherServiceApi.Context;
using WeatherServiceApi.Exceptions;
using WeatherServiceApi.Mappers;
using WeatherServiceApi.Modules.Weather.Repositories;
using WeatherServiceApi.Modules.Weather.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IWeatherRecordRepository, WeatherRecordRepository>();
builder.Services.AddScoped<IWeatherService, WeatherService>();

// Validation
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// MongoDB
string mongoConnectionString = builder.Configuration["MongoSettings:ConnectionString"]!;
string mongoDatabaseName = builder.Configuration["MongoSettings:DatabaseName"]!;

builder.Services.AddSingleton<IMongoClient>(new MongoClient(mongoConnectionString));
builder.Services.AddSingleton(sp =>
    new StoreContext(sp.GetRequiredService<IMongoClient>(), mongoDatabaseName));

//HttpClient
builder.Services.AddHttpClient<IOpenMeteoClient, OpenMeteoClient>();

//AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<WeatherAutoMapperProfile>();
});

builder.Services.AddControllers(options =>
{
    // Validation is handled explicitly via FluentValidation in the controllers, so the
    // implicit ModelState "required" check for non-nullable reference types is disabled
    // to keep a single, consistent error response shape.
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

await app.EnsureIndexesCreatedAsync();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCustomExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();