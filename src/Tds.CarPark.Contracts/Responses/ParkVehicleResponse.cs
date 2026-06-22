namespace Tds.CarPark.Contracts;

public record ParkVehicleResponse(
    string VehicleReg,
    int SpaceNumber,
    DateTime TimeIn);
