
using GameZone.DAL.Data.Contexts;
using GameZone.DAL.Data.Repositories.Interfaces;
using GameZone.DAL.Models.CatgoryModule;
using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.GameModule;

namespace GameZone.DAL.Data.Repositories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDBContext _dbContext;
        private readonly Lazy<IGenericRepository<Game>> _gameRepository;
        private readonly Lazy<IGenericRepository<Device>> _deviceRepository;
        private readonly Lazy<IGenericRepository<Category>> _catgoryRepository;
        public UnitOfWork(ApplicationDBContext dbContext)
        {
            _dbContext = dbContext;
            _gameRepository=new Lazy<IGenericRepository<Game>>(()=>new GenericRepository<Game>(_dbContext));
            _deviceRepository=new Lazy<IGenericRepository<Device>>(()=>new GenericRepository<Device>(_dbContext));
            _catgoryRepository=new Lazy<IGenericRepository<Category>>(()=>new GenericRepository<Category>(_dbContext));

        }
        public IGenericRepository<Game> GameRepository => _gameRepository.Value;

        public IGenericRepository<Device> DeviceRepository => _deviceRepository.Value;

        public IGenericRepository<Category> CatgoryRepository => _catgoryRepository.Value;

        public async Task<int> SaveChangesAsync()
        {
           return await _dbContext.SaveChangesAsync();
        }
    }
}
