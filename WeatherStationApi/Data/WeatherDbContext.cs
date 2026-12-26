using WeatherStationApi.Models;
using Microsoft.EntityFrameworkCore;

namespace WeatherStationApi.Data
{
    public class WeatherDbContext : DbContext
    {
        public WeatherDbContext(DbContextOptions<WeatherDbContext> options) : base(options) { }

        public DbSet<AppUser> Users { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Station> Stations { get; set; }
        public DbSet<Reading> Readings { get; set; }
        public DbSet<Forecast> Forecasts { get; set; }
        public DbSet<Alert> Alerts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AppUser>(e =>
            {
                e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
                e.Property(x => x.Email).HasMaxLength(150).IsRequired();
                e.Property(x => x.Role).HasMaxLength(20);
                e.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<City>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(60).IsRequired();
                e.Property(x => x.Country).HasMaxLength(60);
                e.HasIndex(x => new { x.Name, x.Country }).IsUnique();
            });

            modelBuilder.Entity<Station>(e =>
            {
                e.Property(x => x.Name).HasMaxLength(60).IsRequired();
                e.Property(x => x.ApiKey).HasMaxLength(64).IsRequired();
                e.HasIndex(x => x.ApiKey).IsUnique();
                e.HasOne(x => x.City).WithMany(c => c.Stations).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Reading>(e =>
            {
                e.HasIndex(x => new { x.StationId, x.Time });
                e.HasOne(x => x.Station).WithMany(s => s.Readings).HasForeignKey(x => x.StationId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Forecast>(e =>
            {
                e.Property(x => x.Condition).HasMaxLength(30);
                e.HasIndex(x => new { x.CityId, x.Date }).IsUnique();
                e.HasOne(x => x.City).WithMany(c => c.Forecasts).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Alert>(e =>
            {
                e.Property(x => x.Type).HasMaxLength(20);
                e.Property(x => x.Message).HasMaxLength(200);
                e.HasOne(x => x.City).WithMany(c => c.Alerts).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
