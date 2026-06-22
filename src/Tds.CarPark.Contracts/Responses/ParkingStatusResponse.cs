namespace Tds.CarPark.Contracts;

public record ParkingStatusResponse(
    int AvailableSpaces,
    int OccupiedSpaces);
