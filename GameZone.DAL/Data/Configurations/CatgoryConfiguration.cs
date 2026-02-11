

using GameZone.DAL.Models.CatgoryModule;
using GameZone.DAL.Models.DeviceModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.DAL.Data.Configurations
{
    public class CatgoryConfiguration : BaseEntityConfiguration<Category>, IEntityTypeConfiguration<Category>
    {
        public new void Configure(EntityTypeBuilder<Category> builder)
        {
          base.Configure(builder);
        }

       
    }
}
