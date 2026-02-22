using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FlightApp.Models
{
    public class FlightContextFactory : IDesignTimeDbContextFactory<FlightContext>
    {
        public FlightContext CreateDbContext(string[] args)
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            var connectionString = configuration.GetConnectionString("FlightContext");

            var optionsBuilder = new DbContextOptionsBuilder<FlightContext>();
            optionsBuilder.UseSqlite(connectionString);

            return new FlightContext(optionsBuilder.Options);
        }
    }
}