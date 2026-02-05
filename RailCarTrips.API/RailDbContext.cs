using Microsoft.EntityFrameworkCore;
using RailCarTrips.API.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace RailCarTrips.API
{
    public class RailDbContext : DbContext
    {
        public RailDbContext(DbContextOptions<RailDbContext> options) : base(options) { }

        public DbSet<City> Cities => Set<City>();
        public DbSet<EquipmentEvent> EquipmentEvents => Set<EquipmentEvent>();
        public DbSet<Trip> Trips => Set<Trip>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //TODO: not needed anymore? Was used for setting up initial migrations.
            //modelBuilder.Entity<City>().HasData(
            //    new City { Id = 1, Name = "Vancouver", TimeZoneId = "Pacific Standard Time" },
            //    new City { Id = 2, Name = "Victoria", TimeZoneId = "Pacific Standard Time" },
            //    new City { Id = 3, Name = "Kelowna", TimeZoneId = "Pacific Standard Time" },
            //    new City { Id = 4, Name = "Kamloops", TimeZoneId = "Pacific Standard Time" },
            //    new City { Id = 5, Name = "Prince George", TimeZoneId = "Pacific Standard Time" },
            //    new City { Id = 6, Name = "Calgary", TimeZoneId = "Mountain Standard Time" },
            //    new City { Id = 7, Name = "Edmonton", TimeZoneId = "Mountain Standard Time" },
            //    new City { Id = 8, Name = "Lethbridge", TimeZoneId = "Mountain Standard Time" },
            //    new City { Id = 9, Name = "Red Deer", TimeZoneId = "Mountain Standard Time" },
            //    new City { Id = 10, Name = "Fort McMurray", TimeZoneId = "Mountain Standard Time" },
            //    new City { Id = 11, Name = "Regina", TimeZoneId = "Canada Central Standard Time" },
            //    new City { Id = 12, Name = "Saskatoon", TimeZoneId = "Canada Central Standard Time" },
            //    new City { Id = 13, Name = "Moose Jaw", TimeZoneId = "Canada Central Standard Time" },
            //    new City { Id = 14, Name = "Brandon", TimeZoneId = "Central Standard Time" },
            //    new City { Id = 15, Name = "Winnipeg", TimeZoneId = "Central Standard Time" },
            //    new City { Id = 16, Name = "Thunder Bay", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 17, Name = "Sault Ste. Marie", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 18, Name = "Sudbury", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 19, Name = "North Bay", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 20, Name = "Barrie", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 21, Name = "Toronto", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 22, Name = "Mississauga", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 23, Name = "Hamilton", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 24, Name = "London", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 25, Name = "Kitchener", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 26, Name = "Windsor", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 27, Name = "St. Catharines", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 28, Name = "Oshawa", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 29, Name = "Kingston", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 30, Name = "Ottawa", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 31, Name = "Gatineau", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 32, Name = "Montreal", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 33, Name = "Quebec City", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 34, Name = "Sherbrooke", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 35, Name = "Trois-Rivières", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 36, Name = "Saguenay", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 37, Name = "Rimouski", TimeZoneId = "Eastern Standard Time" },
            //    new City { Id = 38, Name = "Edmundston", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 39, Name = "Fredericton", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 40, Name = "Moncton", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 41, Name = "Saint John", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 42, Name = "Bathurst", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 43, Name = "Charlottetown", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 44, Name = "Summerside", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 45, Name = "Sydney", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 46, Name = "Truro", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 47, Name = "New Glasgow", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 48, Name = "Dartmouth", TimeZoneId = "Atlantic Standard Time" },
            //    new City { Id = 49, Name = "Halifax", TimeZoneId = "Atlantic Standard Time" }
            //);
        }
    }
}
