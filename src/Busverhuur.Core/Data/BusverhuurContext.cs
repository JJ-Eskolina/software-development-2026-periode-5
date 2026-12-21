using Busverhuur.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Busverhuur.Core.Data;

public class BusverhuurContext : DbContext
{
    public BusverhuurContext(DbContextOptions<BusverhuurContext> options)
        : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<VehicleImage> VehicleImages => Set<VehicleImage>();
}
