using Tds.CarPark.Api.Services;

namespace Tds.CarPark.Tests;

public class ParkingChargeCalculatorTests
{
    [Theory]
    [InlineData(1, 4, 0.40)]
    [InlineData(2, 5, 2.00)]
    [InlineData(3, 10, 6.00)]
    public void Calculate_AppliesMinuteRateAndFiveMinuteSurcharge(
        int vehicleType,
        int minutes,
        decimal expected)
    {
        // Arrange
        var timeIn = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var charge = ParkingChargeCalculator.Calculate(
            vehicleType,
            timeIn,
            timeIn.AddMinutes(minutes));

        // Assert
        Assert.Equal(expected, charge);
    }

    [Fact]
    public void Calculate_RoundsPartialMinutesUp()
    {
        // Arrange
        var timeIn = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        
        // Act
        var charge = ParkingChargeCalculator.Calculate(
            vehicleType: 1,
            timeIn,
            timeIn.AddSeconds(61));

        // Assert
        Assert.Equal(0.20m, charge);
    }
}
