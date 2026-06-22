using Microsoft.AspNetCore.Mvc;
using Tds.CarPark.Contracts;
using Tds.CarPark.Api.Services;

namespace Tds.CarPark.Api.Controllers;

[ApiController]
[Route("parking")]
public class ParkingController(IParkingService parkingService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<ParkVehicleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ParkVehicleResponse>> Park(
        ParkVehicleRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await parkingService.ParkAsync(request, cancellationToken));
        }
        catch (CarParkFullException exception)
        {
            return ConflictProblem(exception.Message);
        }
        catch (VehicleAlreadyParkedException exception)
        {
            return ConflictProblem(exception.Message);
        }
    }

    [HttpGet]
    [ProducesResponseType<ParkingStatusResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ParkingStatusResponse>> GetStatus(
        CancellationToken cancellationToken) =>
        Ok(await parkingService.GetStatusAsync(cancellationToken));

    [HttpPost("exit")]
    [ProducesResponseType<ExitVehicleResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ExitVehicleResponse>> Exit(
        ExitVehicleRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await parkingService.ExitAsync(request, cancellationToken));
        }
        catch (VehicleNotFoundException exception)
        {
            return Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Vehicle not found",
                detail: exception.Message);
        }
    }

    private ObjectResult ConflictProblem(string detail) =>
        Problem(
            statusCode: StatusCodes.Status409Conflict,
            title: "Parking request could not be completed",
            detail: detail);
}
