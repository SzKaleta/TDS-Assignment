using Tds.CarPark.Api.Models;

namespace Tds.CarPark.Api.Repositories;

public interface IParkingSpaceRepository
{
    Task<bool> IsVehicleParkedAsync(
        string vehicleReg,
        CancellationToken cancellationToken);

    Task<ParkingSpace?> GetFirstAvailableAsync(CancellationToken cancellationToken);

    Task<ParkingSpace?> GetByVehicleRegAsync(
        string vehicleReg,
        CancellationToken cancellationToken);

    Task<(int AvailableSpaces, int OccupiedSpaces)> GetStatusAsync(
        CancellationToken cancellationToken);

    Task Allocate(
        ParkingSpace space,
        string vehicleReg,
        int vehicleType,
        DateTime timeIn);

    Task Vacate(ParkingSpace space);
}
