

namespace GameZone.BLL.DTOS
{
    public class GameDetailsDTO
    {

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Cover { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public List<DeviceDTO> Devices { get; set; } = new List<DeviceDTO>();
    }
}
