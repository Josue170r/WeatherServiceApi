# Weather Service API

A REST API built with **.NET 6** that retrieves weather data from the [Open-Meteo](https://open-meteo.com/en/docs) provider, caches it in **MongoDB**, and exposes it through simple endpoints — avoiding redundant calls to the external provider for repeated queries.

## Overview

The API supports two ways to query current weather conditions:

- **By coordinates** (latitude/longitude)
- **By city name** (resolved to coordinates via Open-Meteo's Geocoding API)

Both return the same four fields: **temperature, wind direction, wind speed, and sunrise time**.

The first request for a given location triggers a call to Open-Meteo; subsequent requests for the same location within the same 15-minute window are served directly from MongoDB, without hitting the external API again.

## Tech Stack

| Component | Technology |
|---|---|
| Framework | .NET 6 |
| Database | MongoDB (official `MongoDB.Driver`) |
| Object Mapping | AutoMapper |
| Validation | FluentValidation |
| API Documentation | Swagger / OpenAPI |
| External Weather Data | [Open-Meteo](https://open-meteo.com/en/docs) (Forecast + Geocoding APIs) |
| Testing | xUnit + Moq |

## Project Structure

```
WeatherServiceApi/
├── WeatherServiceApi/              # Main API project
│   ├── Context/                    # MongoDB context (StoreContext)
│   ├── Exceptions/                 # Global exception types & handler
│   ├── Mappers/                    # AutoMapper profiles
│   ├── Modules/
│   │   └── Weather/
│   │       ├── Controllers/        # WeatherController
│   │       ├── DTOs/               # Request/response & Open-Meteo response models
│   │       ├── Exceptions/         # Domain-specific exceptions
│   │       ├── Models/             # WeatherRecordModel (MongoDB document)
│   │       ├── Repositories/       # IWeatherRecordRepository + implementation
│   │       ├── Services/           # WeatherService, OpenMeteoClient
│   │       └── Validators/         # FluentValidation validators
│   ├── Repositories/                # Generic IRepository<T>
│   ├── Program.cs
│   ├── appsettings.json
│   └── appsettings.Development.json # Not committed — contains local secrets
├── WeatherServiceTest/               # xUnit test project
├── docker-compose.local.yml          # MongoDB for local development
├── docker-compose.prod.yml           # API + MongoDB, containerized
└── WeatherServiceApi.slnx
```

## Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- [Docker](https://www.docker.com/) (to run MongoDB locally)

## Getting Started

### 1. Create a `.env` file

Create a `.env` file in the repository root with the following structure:

```
MONGO_INITDB_ROOT_USERNAME=admin
MONGO_INITDB_ROOT_PASSWORD=your-password
MONGO_INITDB_DATABASE=WeatherServiceDb
MONGO_PORT=27017
```

### 2. Start MongoDB with Docker Compose

```bash
docker compose -f docker-compose.local.yml up -d
```

This starts **MongoDB** on `localhost:27017`.

### 3. Configure the API's connection string

Create `WeatherServiceApi/appsettings.Development.json` (not committed to source control) with the same credentials used in `.env`:

```json
{
  "MongoSettings": {
    "ConnectionString": "mongodb://admin:your-password@localhost:27017/WeatherServiceDb?authSource=admin",
    "DatabaseName": "WeatherServiceDb"
  }
}
```

### 4. Run the API

```bash
cd WeatherServiceApi
dotnet run
```

The console output will show the actual listening ports (defined in `Properties/launchSettings.json`), typically:

```
Now listening on: https://localhost:7007
Now listening on: http://localhost:5005
```

Swagger UI is available at `/swagger` when running in the `Development` environment.

## Running in Production Mode (Docker)

`docker-compose.prod.yml` builds and runs the API together with MongoDB, both containerized. Configuration is injected via the same `.env` file (extend it with the API's own settings):

```
MONGO_INITDB_ROOT_USERNAME=admin
MONGO_INITDB_ROOT_PASSWORD=your-password
MONGO_INITDB_DATABASE=WeatherServiceDb
MONGO_PORT=27017

ASPNETCORE_ENVIRONMENT=Production
MongoSettings__ConnectionString=mongodb://admin:your-password@mongo:27017/WeatherServiceDb?authSource=admin
MongoSettings__DatabaseName=WeatherServiceDb
```

```bash
docker compose -f docker-compose.prod.yml up -d --build
```

## API Endpoints

### Get weather by coordinates

```
GET /api/weather?latitude={lat}&longitude={lon}
```

**Example:**
```
GET /api/weather?latitude=19.4326&longitude=-99.1332
```

### Get weather by city name

```
GET /api/weather/city?city={cityName}
```

**Example:**
```
GET /api/weather/city?city=Paris
```

### Example response

```json
{
  "latitude": 19.4326,
  "longitude": -99.1332,
  "temperature": 20.6,
  "temperatureUnit": "°C",
  "windSpeed": 4.3,
  "windSpeedUnit": "km/h",
  "windDirection": 156,
  "windDirectionUnit": "°",
  "sunrise": "2026-07-26T06:10:00"
}
```

`sunrise` is returned in the local time of the queried location, resolved automatically from its coordinates — no timezone parameter is required from the client.

## Caching Strategy

- All timestamps are stored in **UTC** in MongoDB.
- Requests are cached using a **15-minute time block** as part of the cache key (`latitude`, `longitude`, `queryBlockUtc`), matching the resolution at which Open-Meteo's `current` weather data itself updates.
- A unique index on `(latitude, longitude, queryBlockUtc)` prevents duplicate cache entries and guards against race conditions when concurrent requests hit the same uncached location — if two requests try to cache the same location/block simultaneously, the losing request transparently reads back the record persisted by the winner instead of failing.
- The `sunrise` field is converted back to the location's local time (using the timezone resolved by Open-Meteo) only at the point of returning the response — internal storage always remains UTC.

## Validation

Query parameters are validated with FluentValidation before reaching the service layer. Invalid requests (e.g., out-of-range coordinates, empty city name) return a `400 Bad Request` with a descriptive message.

## Running Tests

```bash
cd WeatherServiceTest
dotnet test
```

Tests cover the core `WeatherService` behavior:
- Returns cached data without calling the external API when a valid cache entry exists.
- Calls Open-Meteo and persists a new record when no cache entry is found.
- Propagates domain exceptions (e.g., city not found) to the caller.
- Propagates database exceptions when persisting a new record fails.
- Returns the winning record when a concurrent request already cached the same location/time block.

## Error Handling

The API uses a centralized exception handler (`UseCustomExceptionHandler`) that maps domain and validation exceptions to appropriate HTTP status codes, and logs unhandled (500-level) errors separately from expected business errors.

```json
{
  "message": "Descriptive error message",
  "statusCode": 400
} 
```