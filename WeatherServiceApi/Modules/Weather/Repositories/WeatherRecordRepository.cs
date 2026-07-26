using MongoDB.Bson;
using MongoDB.Driver;
using WeatherServiceApi.Context;
using WeatherServiceApi.Modules.Weather.Exceptions;
using WeatherServiceApi.Modules.Weather.Models;

namespace WeatherServiceApi.Modules.Weather.Repositories
{
    public class WeatherRecordRepository : IWeatherRecordRepository
    {
        private readonly StoreContext _context;

        public WeatherRecordRepository(StoreContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<WeatherRecordModel>> Get()
        {
            return await _context.WeatherRecords.Find(_ => true).ToListAsync();
        }

        public async Task<WeatherRecordModel?> GetById(ObjectId id)
        {
            return await _context.WeatherRecords.Find(r => r.Id == id).FirstOrDefaultAsync();
        }

        public async Task Save(WeatherRecordModel entity)
        {
            try
            {
                await _context.WeatherRecords.InsertOneAsync(entity);
            }
            catch (MongoWriteException ex)
            {
                throw new WeatherDatabaseException("Failed to save weather record to the database.", ex);
            }
        }

        public async Task Update(ObjectId id, WeatherRecordModel entity)
        {
            var result = await _context.WeatherRecords.ReplaceOneAsync(r => r.Id == id, entity);

            if (result.MatchedCount == 0)
            {
                throw new WeatherRecordNotFoundException(id);
            }
        }

        public async Task Delete(ObjectId id)
        {
            var result = await _context.WeatherRecords.DeleteOneAsync(r => r.Id == id);

            if (result.DeletedCount == 0)
            {
                throw new WeatherRecordNotFoundException(id);
            }
        }

        public async Task<WeatherRecordModel?> FindByCoordinates(double latitude, double longitude, DateTime queryBlock)
        {
            var filter = Builders<WeatherRecordModel>.Filter.And(
                Builders<WeatherRecordModel>.Filter.Eq(r => r.Latitude, latitude),
                Builders<WeatherRecordModel>.Filter.Eq(r => r.Longitude, longitude),
                Builders<WeatherRecordModel>.Filter.Eq(r => r.QueryBlockUtc, queryBlock)
            );

            return await _context.WeatherRecords.Find(filter).FirstOrDefaultAsync();
        }
    }
}
