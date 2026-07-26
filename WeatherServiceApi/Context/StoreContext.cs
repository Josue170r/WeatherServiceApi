using MongoDB.Driver;
using WeatherServiceApi.Modules.Weather.Models;

namespace WeatherServiceApi.Context
{
    public class StoreContext
    {
        private readonly IMongoDatabase _database;

        public StoreContext(IMongoClient client, string databaseName)
        {
            _database = client.GetDatabase(databaseName);
        }

        public IMongoCollection<WeatherRecordModel> WeatherRecords =>
            _database.GetCollection<WeatherRecordModel>("WeatherRecords");
    }
}
