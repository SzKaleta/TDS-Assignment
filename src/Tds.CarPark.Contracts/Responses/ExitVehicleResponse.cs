namespace Tds.CarPark.Contracts;

public record ExitVehicleResponse(
    string VehicleReg,
    double VehicleCharge,
    DateTime TimeIn,
    DateTime TimeOut);
