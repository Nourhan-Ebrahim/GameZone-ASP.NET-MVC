
using GameZone.DAL.Models.GameModule;
using GameZone.DAL.Models.Shared;

namespace GameZone.DAL.Models.CatgoryModule
{
    public class Category :BaseEntity
    {
      
        public virtual ICollection<Game> Games { get; set; }=new HashSet<Game>();
    }
}
