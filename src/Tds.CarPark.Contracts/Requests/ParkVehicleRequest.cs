using System.ComponentModel.DataAnnotations;

namespace Tds.CarPark.Contracts;

public record ParkVehicleRequest(
    [Required, StringLength(20, MinimumLength = 1)] string VehicleReg,
    [Range(1, 3)] int VehicleType);
