using Microsoft.EntityFrameworkCore;
using Tds.CarPark.Api.Models;

namespace Tds.CarPark.Api;

public class DbContext(DbContextOptions<DbContext> options)
    : Microsoft.EntityFrameworkCore.DbContext(options)
{
    public DbSet<ParkingSpace> ParkingSpaces => Set<ParkingSpace>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ParkingSpace>(entity =>
        {
            entity.HasKey(space => space.SpaceNumber);
            entity.Property(space => space.VehicleReg).HasMaxLength(20);

            entity.HasData(Enumerable.Range(1, 10)
                .Select(number => new ParkingSpace(number)));
        });
    }
}
