using Tds.CarPark.Api.Models;
using Tds.CarPark.Api.Repositories;
using Tds.CarPark.Contracts;

namespace Tds.CarPark.Api.Services;

public class ParkingService(
    IParkingSpaceRepository parkingSpaceRepository,
    TimeProvider timeProvider) : IParkingService
{
    private static readonly SemaphoreSlim AllocationLock = new(1, 1);

    public async Task<ParkVehicleResponse> ParkAsync(
        ParkVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicleReg = NormalizeRegistration(request.VehicleReg);

        await AllocationLock.WaitAsync(cancellationToken);
        try
        {
            if (await parkingSpaceRepository.IsVehicleParkedAsync(
                    vehicleReg,
                    cancellationToken))
            {
                throw new VehicleAlreadyParkedException(vehicleReg);
            }

            var space = await parkingSpaceRepository.GetFirstAvailableAsync(cancellationToken)
                ?? throw new CarParkFullException();

            var timeIn = timeProvider.GetUtcNow().UtcDateTime;
            ValidateSpaceNumber(space.SpaceNumber);
            ValidateAllocation(space, vehicleReg, request.VehicleType);
            await parkingSpaceRepository.Allocate(
                space,
                vehicleReg,
                request.VehicleType,
                timeIn);

            return new ParkVehicleResponse(vehicleReg, space.SpaceNumber, timeIn);
        }
        finally
        {
            AllocationLock.Release();
        }
    }

    public async Task<ParkingStatusResponse> GetStatusAsync(
        CancellationToken cancellationToken)
    {
        var status = await parkingSpaceRepository.GetStatusAsync(cancellationToken);

        return new ParkingStatusResponse(
            status.AvailableSpaces,
            status.OccupiedSpaces);
    }

    public async Task<ExitVehicleResponse> ExitAsync(
        ExitVehicleRequest request,
        CancellationToken cancellationToken)
    {
        var vehicleReg = NormalizeRegistration(request.VehicleReg);

        await AllocationLock.WaitAsync(cancellationToken);
        try
        {
            var space = await parkingSpaceRepository.GetByVehicleRegAsync(
                vehicleReg,
                cancellationToken)
                ?? throw new VehicleNotFoundException(vehicleReg);

            var timeIn = space.TimeIn
                ?? throw new InvalidOperationException("Parking record has no entry time.");
            var vehicleType = space.VehicleType
                ?? throw new InvalidOperationException("Parking record has no vehicle type.");
            var timeOut = timeProvider.GetUtcNow().UtcDateTime;
            var charge = ParkingChargeCalculator.Calculate(vehicleType, timeIn, timeOut);

            ValidateSpaceNumber(space.SpaceNumber);
            await parkingSpaceRepository.Vacate(space);

            return new ExitVehicleResponse(
                vehicleReg,
                decimal.ToDouble(charge),
                timeIn,
                timeOut);
        }
        finally
        {
            AllocationLock.Release();
        }
    }

    private static string NormalizeRegistration(string vehicleReg) =>
        vehicleReg.Trim().ToUpperInvariant();

    private static void ValidateAllocation(
        ParkingSpace space,
        string vehicleReg,
        int vehicleType)
    {
        if (space.IsOccupied)
        {
            throw new InvalidOperationException(
                $"Parking space {space.SpaceNumber} is already occupied.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(vehicleReg);

        if (vehicleType is < 1 or > 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(vehicleType),
                "Vehicle type must be 1, 2 or 3.");
        }
    }

    private static void ValidateSpaceNumber(int spaceNumber)
    {
        if (spaceNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(spaceNumber),
                "Space number must be greater than zero.");
        }
    }
}
