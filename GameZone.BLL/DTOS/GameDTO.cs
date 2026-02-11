

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;


namespace GameZone.BLL.DTOS
{
    public class GameDTO
    {

       
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Cover { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public List<DeviceDTO> Devices { get; set; } = new List<DeviceDTO>();
    }
}
