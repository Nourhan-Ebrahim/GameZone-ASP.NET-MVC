

using GameZone.DAL.Models.CatgoryModule;
using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.GameModule;

namespace GameZone.DAL.Data.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        IGenericRepository<Game> GameRepository { get; }
        IGenericRepository<Device> DeviceRepository { get; }
        IGenericRepository<Category> CatgoryRepository { get; }
        Task<int> SaveChangesAsync();

    }
}
