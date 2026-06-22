using Microsoft.EntityFrameworkCore;
using Tds.CarPark.Api.Models;
using ApiDbContext = Tds.CarPark.Api.DbContext;

namespace Tds.CarPark.Api.Repositories;

public class ParkingSpaceRepository(ApiDbContext dbContext)
    : IParkingSpaceRepository
{
    public Task<bool> IsVehicleParkedAsync(
        string vehicleReg,
        CancellationToken cancellationToken) =>
        dbContext.ParkingSpaces.AnyAsync(
            space => space.VehicleReg == vehicleReg,
            cancellationToken);

    public Task<ParkingSpace?> GetFirstAvailableAsync(
        CancellationToken cancellationToken) =>
        dbContext.ParkingSpaces
            .OrderBy(space => space.SpaceNumber)
            .FirstOrDefaultAsync(space => space.VehicleReg == null, cancellationToken);

    public Task<ParkingSpace?> GetByVehicleRegAsync(
        string vehicleReg,
        CancellationToken cancellationToken) =>
        dbContext.ParkingSpaces.FirstOrDefaultAsync(
            space => space.VehicleReg == vehicleReg,
            cancellationToken);

    public async Task<(int AvailableSpaces, int OccupiedSpaces)> GetStatusAsync(
        CancellationToken cancellationToken)
    {
        var occupiedSpaces = await dbContext.ParkingSpaces.CountAsync(
            space => space.VehicleReg != null,
            cancellationToken);
        var totalSpaces = await dbContext.ParkingSpaces.CountAsync(cancellationToken);

        return (totalSpaces - occupiedSpaces, occupiedSpaces);
    }

    public async Task Allocate(
        ParkingSpace space,
        string vehicleReg,
        int vehicleType,
        DateTime timeIn)
    {
        var allocatedSpace = new ParkingSpace(
            space.SpaceNumber,
            vehicleReg,
            vehicleType,
            timeIn);

        space.ReplaceBy(allocatedSpace);
        await dbContext.SaveChangesAsync();
    }

    public async Task Vacate(ParkingSpace space)
    {
        var availableSpace = new ParkingSpace(space.SpaceNumber);
        space.ReplaceBy(availableSpace);
        await dbContext.SaveChangesAsync();
    }
}
