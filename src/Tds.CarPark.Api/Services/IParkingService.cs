using Tds.CarPark.Contracts;

namespace Tds.CarPark.Api.Services;

public interface IParkingService
{
    Task<ParkVehicleResponse> ParkAsync(
        ParkVehicleRequest request,
        CancellationToken cancellationToken);

    Task<ParkingStatusResponse> GetStatusAsync(CancellationToken cancellationToken);

    Task<ExitVehicleResponse> ExitAsync(
        ExitVehicleRequest request,
        CancellationToken cancellationToken);
}
