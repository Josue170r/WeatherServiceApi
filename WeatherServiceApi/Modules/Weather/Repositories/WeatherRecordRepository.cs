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
        private readonly ILogger<WeatherRecordRepository> _logger;

        public WeatherRecordRepository(StoreContext context, ILogger<WeatherRecordRepository> logger)
        {
            _context = context;
            _logger = logger;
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
            catch (MongoWriteException ex) when (ex.WriteError?.Category == ServerErrorCategory.DuplicateKey)
            {
                // Expected under concurrent requests for the same location/time block: the
                // unique index rejects the loser of the race. The caller re-reads the winning record.
                _logger.LogInformation(
                    "Concurrent insert detected for location ({Latitude}, {Longitude}) block {QueryBlockUtc}; another request already cached it.",
                    entity.Latitude, entity.Longitude, entity.QueryBlockUtc);
                throw new DuplicateWeatherRecordException("A weather record for this location and time block already exists.", ex);
            }
            catch (MongoWriteException ex)
            {
                _logger.LogError(ex, "Failed to save weather record to the database.");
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
