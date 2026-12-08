using OnionApp.Domain.Entities.Common;

namespace OnionApp.Application.Interfaces.PersistenceContracts
{
    public interface IRepository<TEntity> where TEntity : BaseEntity
    {

        Task<List<TEntity>> GetAllAsync();
        IQueryable<TEntity> GetQueryable(); 
        Task<TEntity> GetByIdAsync(int id);
        Task CreateAsync(TEntity entity);
        void Update(TEntity entity);
        void Delete(TEntity entity);


    }
}
