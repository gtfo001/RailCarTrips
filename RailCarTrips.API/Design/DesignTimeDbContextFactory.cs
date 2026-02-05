using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;

namespace RailCarTrips.API.Design
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RailDbContext>
    {
        public RailDbContext CreateDbContext(string[] args)
        {
            var conn = Environment.GetEnvironmentVariable("RailDb")
                       ?? "Server=(localdb)\\MSSQLLocalDB;Database=RailCarTripsDb;Trusted_Connection=True;MultipleActiveResultSets=true";

            var builder = new DbContextOptionsBuilder<RailDbContext>();
            builder.UseSqlServer(conn);
            return new RailDbContext(builder.Options);
        }
    }
}