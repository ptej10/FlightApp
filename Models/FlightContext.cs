using System;
using Microsoft.EntityFrameworkCore;

namespace FlightApp.Models
{
    public class FlightContext : DbContext
    {
        public FlightContext(DbContextOptions<FlightContext> options)
            : base(options)
        {
        }

        public DbSet<FlightInfo> Flights { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FlightInfo>().HasData(
                new FlightInfo
                {
                    Id = 1,
                    FlightNumber = "UA3321",
                    From = "Chicago",
                    To = "New York",
                    DepartureDate = new DateTime(2026, 2, 15),
                    Price = 235m
                },
                new FlightInfo
                {
                    Id = 2,
                    FlightNumber = "QA1078",
                    From = "Dubai",
                    To = "London",
                    DepartureDate = new DateTime(2026, 3, 1),
                    Price = 590m
                },
                new FlightInfo
                {
                    Id = 3,
                    FlightNumber = "CA9087",
                    From = "Hong Kong",
                    To = "San Francisco",
                    DepartureDate = new DateTime(2026, 6, 15),
                    Price = 900m
                }
            );
        }
    }
}