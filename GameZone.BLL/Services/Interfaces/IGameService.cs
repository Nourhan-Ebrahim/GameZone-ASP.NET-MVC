

using GameZone.BLL.DTOS;

namespace GameZone.BLL.Services.Interfaces
{
    public interface IGameService
    {
        //GetALL
        public Task<IEnumerable<GameDTO>> GetAll();
        //Add
        public Task<int> Create(CreateGameDTO createGameDTO);
        public Task <GameDetailsDTO> GetById(int id);   
        public Task<int> Update (UpdatedGameDTO updatedGameDTO);
        public Task <bool> Delete (int id);

    }
}
