
using GameZone.DAL.Models.CatgoryModule;
using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.Shared;

namespace GameZone.DAL.Models.GameModule
{
    public class Game:BaseEntity
    {
        
        public string Description { get; set; }
        public string Cover { get; set; }
        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }
        public virtual ICollection<Device> Device { get; set; }=new HashSet<Device>();
    }
}
