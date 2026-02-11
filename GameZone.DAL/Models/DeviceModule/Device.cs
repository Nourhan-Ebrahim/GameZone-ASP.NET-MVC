

using GameZone.DAL.Models.GameModule;
using GameZone.DAL.Models.Shared;

namespace GameZone.DAL.Models.DeviceModule
{
    public class Device :BaseEntity
    {
        public string Icon { get; set; }
        public virtual ICollection<Game> Game { get; set; }=new HashSet<Game>();
    }
}
