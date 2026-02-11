

using GameZone.DAL.Models.CatgoryModule;
using GameZone.DAL.Models.DeviceModule;
using GameZone.DAL.Models.GameModule;
using Microsoft.EntityFrameworkCore;

namespace GameZone.DAL.Data.Contexts
{
    public class ApplicationDBContext : DbContext
    {

        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options):base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Category>().HasData(new Category { Id = 1, Name = "Action" },
                                               new Category { Id = 2, Name = "Adventure" },
                                               new Category { Id = 3, Name = "RPG" },
                                               new Category { Id = 4, Name = "Strategy" },
                                               new Category { Id = 5, Name = "Simulation" });
            modelBuilder.Entity<Device>().HasData(
                                              new Device { Id = 1, Name = "PlayStation" ,Icon="bi bi-playstation"},
                                              new Device { Id = 2, Name = "Xbox",Icon="bi bi-xbox" },

                                              new Device { Id = 3, Name = "Nintendo Switch" ,Icon="bi bi-nintendo-switch"},
                                              new Device { Id=4,Name="PC" ,Icon="bi bi-pc-display"}
                                              );
            modelBuilder.Entity<Game>()
    .HasMany(g => g.Device)
    .WithMany(d => d.Game)
    .UsingEntity(j => j.ToTable("DeviceGame"));
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDBContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Game> Games { get; set; }
        public DbSet<Category> Catgories { get; set; }
        public DbSet<Device> Devices { get; set; }
    }
}
