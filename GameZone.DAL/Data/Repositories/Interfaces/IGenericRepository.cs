

using GameZone.DAL.Models.Shared;

namespace GameZone.DAL.Data.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        //Get All
         Task<IEnumerable<TEntity>> GetAllAsync();
        //Get By Id
         Task<TEntity?> GetByIdAsync(int id);
        //Add
         void  Add(TEntity entity);
        //Update
         void Update(TEntity entity);
        //Delete
         void Delete(TEntity entity);
    }
}
