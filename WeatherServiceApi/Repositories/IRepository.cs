using MongoDB.Bson;

namespace WeatherServiceApi.Repositories
{
     public interface IRepository<TEntity>
    {
        Task<IEnumerable<TEntity>> Get();
        Task<TEntity?> GetById(ObjectId id);
        Task Save(TEntity entity);
        Task Update(ObjectId id, TEntity entity);
        Task Delete(ObjectId id);
    }
}
