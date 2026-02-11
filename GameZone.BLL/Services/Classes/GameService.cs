
using AutoMapper;
using GameZone.BLL.DTOS;
using GameZone.BLL.Services.Interfaces;
using GameZone.DAL.Data.Repositories.Interfaces;
using GameZone.DAL.Models.GameModule;

namespace GameZone.BLL.Services.Classes
{
    public class GameService (IUnitOfWork _unitOfWork,IMapper _mapper,IAttachmentService _attachmentService) : IGameService
    {
        public async Task<int> Create(CreateGameDTO createGameDTO)
        {
            var game=_mapper.Map<CreateGameDTO,Game>(createGameDTO);
            foreach (var deviceId in createGameDTO.SelectedDevices)
            {
                var device = await _unitOfWork.DeviceRepository.GetByIdAsync(deviceId);
                if (device != null)
                    game.Device.Add(device);
            }

            string? imageName=_attachmentService.Upload(createGameDTO.Cover, "images");
            game.Cover = imageName;
            _unitOfWork.GameRepository.Add(game);
            return await _unitOfWork.SaveChangesAsync();
        
        }

        public async Task<bool> Delete(int id)
        {
            var game = await _unitOfWork.GameRepository.GetByIdAsync(id);
            if (game == null) return false;
            else
            {
                _unitOfWork.GameRepository.Delete(game);
                return await _unitOfWork.SaveChangesAsync()>0?true:false;
            }
        }

        public async Task<IEnumerable<GameDTO>> GetAll()
        {
            var games = await _unitOfWork.GameRepository.GetAllAsync();
            var gameDTO = _mapper.Map<IEnumerable<GameDTO>>(games);
            return gameDTO;
        }

        public async Task<GameDetailsDTO> GetById(int id)
        {
         var game = await _unitOfWork.GameRepository.GetByIdAsync(id);
            return new GameDetailsDTO
            {
                Id = game.Id,
                Cover=game.Cover,
                Name = game.Name,
                Description = game.Description,
                CategoryName=game.Category.Name,
                Devices = game.Device.Select(d => new DeviceDTO
                {
                    Name = d.Name,
                    Icon = d.Icon
                }).ToList()
            };
        }

        public async Task<int> Update(UpdatedGameDTO dto)
        {
            var game = await _unitOfWork.GameRepository.GetByIdAsync(dto.Id);
            if (game == null) throw new Exception("Game not found");

      
            game.Name = dto.Name;
            game.Description = dto.Description;
            game.CategoryId = dto.CategoryId;

          
            if (dto.Cover != null && dto.Cover.Length > 0)
            {
              
                string? fileName =_attachmentService.Upload(dto.Cover, "images"); // Folder "images"
                if (fileName != null)
                {
                    game.Cover = fileName;
                }
                else
                {
                    
                    game.Cover = dto.CurrentCover;
                }
            }
            else
            {
                game.Cover = dto.CurrentCover;
            }

           
            game.Device.Clear();
            var devices = await _unitOfWork.DeviceRepository.GetAllAsync();
            foreach (var d in devices.Where(d => dto.SelectedDevices.Contains(d.Id)))
            {
                game.Device.Add(d);
            }

            _unitOfWork.GameRepository.Update(game);
            return await _unitOfWork.SaveChangesAsync();
        }

    }
}
