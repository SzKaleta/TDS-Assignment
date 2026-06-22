using System.ComponentModel.DataAnnotations;

namespace Tds.CarPark.Contracts;

public record ExitVehicleRequest(
    [Required, StringLength(20, MinimumLength = 1)] string VehicleReg);
