using Microsoft.EntityFrameworkCore;
using Tds.CarPark.Api.Models;
using Tds.CarPark.Api.Repositories;
using Tds.CarPark.Api.Services;
using Tds.CarPark.Contracts;
using ApiDbContext = Tds.CarPark.Api.DbContext;

namespace Tds.CarPark.Tests;

public class ParkingServiceTests
{
    [Fact]
    public async Task ParkAsync_AllocatesFirstAvailableSpace()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        var occupiedSpace = new ParkingSpace(1);
        dbContext.ParkingSpaces.AddRange(
            occupiedSpace,
            new ParkingSpace(2),
            new ParkingSpace(3));
        var repository = new ParkingSpaceRepository(dbContext);
        await repository.Allocate(
            occupiedSpace,
            "TAKEN",
            1,
            DateTime.UtcNow);
        var service = new ParkingService(repository, TimeProvider.System);
        
        // Act
        var result = await service.ParkAsync(
            new ParkVehicleRequest(" ab12 cde ", 2),
            CancellationToken.None);

        // Assert
        Assert.Equal("AB12 CDE", result.VehicleReg);
        Assert.Equal(2, result.SpaceNumber);
    }

    [Fact]
    public async Task ExitAsync_FreesSpace()
    {
        // Arrange
        await using var dbContext = CreateDbContext();
        var occupiedSpace = new ParkingSpace(1);
        dbContext.ParkingSpaces.Add(occupiedSpace);
        var repository = new ParkingSpaceRepository(dbContext);
        await repository.Allocate(
            occupiedSpace,
            "AB12 CDE",
            1,
            DateTime.UtcNow.AddMinutes(-5));
        var service = new ParkingService(repository, TimeProvider.System);

        // Act
        var result = await service.ExitAsync(
            new ExitVehicleRequest("ab12 cde"),
            CancellationToken.None);

        // Assert
        Assert.True(result.VehicleCharge >= 1.50);
        Assert.Null((await dbContext.ParkingSpaces.SingleAsync()).VehicleReg);
    }

    private static ApiDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ApiDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApiDbContext(options);
    }
}
