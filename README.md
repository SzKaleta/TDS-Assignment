# TDS Car Park API

An ASP.NET Core Web API for allocating parking spaces, reporting capacity, and
calculating parking charges when vehicles exit.

The solution targets .NET 10 and uses EF Core's in-memory database provider.

## Solution structure

- `src/Tds.CarPark.Api` - controllers, business logic, repository, and persistence.
- `src/Tds.CarPark.Contracts` - version `1.0.0` request and response contracts.
- `tests/Tds.CarPark.Tests` - unit tests for parking behavior and charge calculation.

## Prerequisites

- .NET SDK `10.0.301`
- An IDE that supports .NET 10, or the .NET CLI

Visual Studio 2019 does not support targeting .NET 10.

## Run locally

From the repository root:

```powershell
dotnet restore
dotnet run --project .\src\Tds.CarPark.Api
```

The default development URLs are:

- `http://localhost:5195`
- `https://localhost:7125`

Swagger UI is available in the Development environment at:

```text
http://localhost:5195/swagger
```

## API endpoints

### Park a vehicle

```http
POST /parking
Content-Type: application/json

{
  "VehicleReg": "AB12 CDE",
  "VehicleType": 2
}
```

Example response:

```json
{
  "VehicleReg": "AB12 CDE",
  "SpaceNumber": 1,
  "TimeIn": "2026-06-22T12:00:00Z"
}
```

### Get parking status

```http
GET /parking
```

Example response:

```json
{
  "AvailableSpaces": 9,
  "OccupiedSpaces": 1
}
```

### Exit a vehicle

```http
POST /parking/exit
Content-Type: application/json

{
  "VehicleReg": "AB12 CDE"
}
```

Example response:

```json
{
  "VehicleReg": "AB12 CDE",
  "VehicleCharge": 2.0,
  "TimeIn": "2026-06-22T12:00:00Z",
  "TimeOut": "2026-06-22T12:05:00Z"
}
```

`VehicleType` must be one of:

| Value | Vehicle | Rate |
| --- | --- | --- |
| `1` | Small car | £0.10/minute |
| `2` | Medium car | £0.20/minute |
| `3` | Large car | £0.40/minute |

## Run tests

```powershell
dotnet test
```

## Database setup and seed data

No external database or setup script is required. At startup, the application
creates an EF Core in-memory database and seeds parking spaces numbered 1
through 10.

Data is lost when the application process stops. To change the capacity, update
the seeded range in `src/Tds.CarPark.Api/DbContext.cs`.

## Assumptions

- The car park contains 10 spaces.
- The first available space is the free space with the lowest number.
- Times are recorded and returned in UTC.
- Registrations are trimmed and normalized to upper case.
- A vehicle cannot occupy more than one space at a time.
- Each started minute is charged using `Math.Ceiling`.
- An additional £1 is charged for each completed five-minute interval.
- A zero-duration stay costs £0.
- Monetary calculations use `decimal` internally and are converted to `double`
  because the required response contract defines `VehicleCharge` as a double.
- In-process synchronization prevents concurrent requests from allocating the
  same space. This does not coordinate multiple API instances.

## Error handling

- Invalid request bodies and vehicle types return `400 Bad Request`.
- Parking an already parked vehicle returns `409 Conflict`.
- Attempting to park when the car park is full returns `409 Conflict`.
- Exiting a vehicle that is not parked returns `404 Not Found`.
- Error responses use ASP.NET Core Problem Details.
