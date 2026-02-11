

using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.GameModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.DAL.Data.Configurations
{
    public class GameConfiguration : BaseEntityConfiguration<Game>, IEntityTypeConfiguration<Game>
    {
        public new  void Configure(EntityTypeBuilder<Game> builder)
        {
           
            builder.Property(g=>g.Description).HasColumnType("varchar(2500)");
            builder.Property(g => g.Cover).HasColumnType("varchar(500)");
            base.Configure(builder);

        }
    }
}
