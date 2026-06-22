namespace Tds.CarPark.Api.Models;

public class ParkingSpace
{
    public ParkingSpace(int spaceNumber)
    {
        SpaceNumber = spaceNumber;
    }

    internal ParkingSpace(
        int spaceNumber,
        string vehicleReg,
        int vehicleType,
        DateTime timeIn)
        : this(spaceNumber)
    {
        VehicleReg = vehicleReg;
        VehicleType = vehicleType;
        TimeIn = timeIn;
    }

    public int SpaceNumber { get; private set; }
    public string? VehicleReg { get; private set; }
    public int? VehicleType { get; private set; }
    public DateTime? TimeIn { get; private set; }

    public bool IsOccupied => VehicleReg is not null;

    public void ReplaceBy(ParkingSpace source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (SpaceNumber != source.SpaceNumber)
        {
            throw new InvalidOperationException(
                "A parking space cannot be updated from a different space.");
        }

        VehicleReg = source.VehicleReg;
        VehicleType = source.VehicleType;
        TimeIn = source.TimeIn;
    }
}
