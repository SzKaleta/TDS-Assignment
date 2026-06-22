namespace Tds.CarPark.Api.Services;

public static class ParkingChargeCalculator
{
    public static decimal Calculate(int vehicleType, DateTime timeIn, DateTime timeOut)
    {
        if (vehicleType is < 1 or > 3)
        {
            throw new ArgumentOutOfRangeException(
                nameof(vehicleType),
                "Vehicle type must be 1, 2 or 3.");
        }

        if (timeOut < timeIn)
        {
            throw new ArgumentOutOfRangeException(
                nameof(timeOut),
                "Exit time cannot be before entry time.");
        }

        var elapsedMinutes = (timeOut - timeIn).TotalMinutes;
        var chargedMinutes = (int)Math.Ceiling(elapsedMinutes);
        var completedFiveMinuteIntervals = (int)Math.Floor(elapsedMinutes / 5);
        var ratePerMinute = vehicleType switch
        {
            1 => 0.10m,
            2 => 0.20m,
            3 => 0.40m,
            _ => throw new InvalidOperationException("Unsupported vehicle type.")
        };

        return decimal.Round(
            chargedMinutes * ratePerMinute + completedFiveMinuteIntervals,
            2,
            MidpointRounding.AwayFromZero);
    }
}
