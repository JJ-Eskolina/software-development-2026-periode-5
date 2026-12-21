using Busverhuur.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace Busverhuur.Tests;

public class DatabaseTests
{
    [Fact]
    public async Task Reservation_with_unknown_vehicle_is_rejected_by_foreign_key()
    {
        using var database = new TestDatabase();
        await using var context = database.CreateContext();

        context.Reservations.Add(NewReservation(vehicleId: 999));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    [Fact]
    public async Task Deleting_a_vehicle_also_deletes_its_images()
    {
        using var database = new TestDatabase();
        await using (var context = database.CreateContext())
        {
            var vehicle = NewVehicle();
            vehicle.Images.Add(new VehicleImage { FileName = "bus.png", ContentType = "image/png", Data = [1, 2, 3] });
            context.Vehicles.Add(vehicle);
            await context.SaveChangesAsync();

            context.Vehicles.Remove(vehicle);
            await context.SaveChangesAsync();
        }

        await using var verify = database.CreateContext();
        Assert.Equal(0, await verify.VehicleImages.CountAsync());
    }

    private static Vehicle NewVehicle() => new()
    {
        Name = "Mercedes Sprinter",
        LicensePlate = "XX-123-YY",
        Type = "Minibus"
    };

    private static Reservation NewReservation(int vehicleId) => new()
    {
        CustomerName = "Test Klant",
        ReservationNumber = "RES-TEST-1",
        Status = "Bevestigd",
        StartDate = new DateTime(2026, 1, 1),
        EndDate = new DateTime(2026, 1, 2),
        VehicleId = vehicleId
    };
}
