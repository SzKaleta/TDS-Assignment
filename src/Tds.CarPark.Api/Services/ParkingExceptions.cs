namespace Tds.CarPark.Api.Services;

public class CarParkFullException()
    : InvalidOperationException("The car park is full.");

public class VehicleAlreadyParkedException(string vehicleReg)
    : InvalidOperationException($"Vehicle '{vehicleReg}' is already parked.");

public class VehicleNotFoundException(string vehicleReg)
    : KeyNotFoundException($"Vehicle '{vehicleReg}' is not parked.");
