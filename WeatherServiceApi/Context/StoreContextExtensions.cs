using MongoDB.Driver;
using WeatherServiceApi.Modules.Weather.Models;

namespace WeatherServiceApi.Context
{
    public static class StoreContextExtensions
    {
        public static async Task EnsureIndexesCreatedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<StoreContext>();

            var indexKeys = Builders<WeatherRecordModel>.IndexKeys
                .Ascending(r => r.Latitude)
                .Ascending(r => r.Longitude)
                .Ascending(r => r.QueryBlockUtc);

            var indexModel = new CreateIndexModel<WeatherRecordModel>(
                indexKeys,
                new CreateIndexOptions { Unique = true });

            await context.WeatherRecords.Indexes.CreateOneAsync(indexModel);
        }
    }
}
