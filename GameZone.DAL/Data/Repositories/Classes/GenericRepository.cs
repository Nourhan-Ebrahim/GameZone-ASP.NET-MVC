

using GameZone.DAL.Data.Contexts;
using GameZone.DAL.Data.Repositories.Interfaces;
using GameZone.DAL.Models.Shared;
using Microsoft.EntityFrameworkCore;

namespace GameZone.DAL.Data.Repositories.Classes
{
    public class GenericRepository<TEntity>(ApplicationDBContext _dbContext) : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        public void Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
        }



        public void Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
        }



        public async Task<IEnumerable<TEntity>> GetAllAsync()
        {
           return await _dbContext.Set<TEntity>().ToListAsync();

        }

        public async Task<TEntity?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id);
        }

        public void Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);   
        }

       
    }
}
