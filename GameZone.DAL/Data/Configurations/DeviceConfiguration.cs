
using GameZone.DAL.Models.DeviceModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameZone.DAL.Data.Configurations
{
    public class DeviceConfiguration : BaseEntityConfiguration<Device>, IEntityTypeConfiguration<Device>
    {
        public new void Configure(EntityTypeBuilder<Device> builder)
        {

            builder.Property(d => d.Icon).HasColumnType("varchar(100)");
            base.Configure(builder);
        }
    }
}
