

using AutoMapper;
using GameZone.BLL.DTOS;
using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.GameModule;

namespace GameZone.BLL.Mapping
{
    public class MappingProfile : Profile {


        public MappingProfile() {
            CreateMap<CreateGameDTO, Game>()
        .ForMember(dest => dest.Device, opt => opt.Ignore());
            CreateMap<Game, GameDTO>()
           .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
           .ForMember(dest => dest.Devices, opt => opt.MapFrom(src => src.Device.Select(d => new DeviceDTO
           {
               Name = d.Name,
               Icon = d.Icon
           }).ToList()));

        }





    }
    }

    

