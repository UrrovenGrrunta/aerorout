# AeroRoute — Maintenance Documentation

## Purpose

This document describes the structure of AeroRoute and provides guidance for maintaining, testing and modifying the application.

## Development Environment

AeroRoute is developed using C# and .NET 10.

The solution contains the main application and an xUnit test project.

## Project Components

| Component | Responsibility |
|---|---|
| `Program.cs` | Application entry point and console workflow |
| `Airport.cs` | Airport data model |
| `Validators.cs` | Input validation |
| `AirportCsvLoader.cs` | Airport CSV file reading and parsing |
| `AirportLookup.cs` | Airport lookup by ICAO |
| `Calculations.cs` | Distance and flight time calculations |
| `RouteExporter.cs` | Flight plan export |
| `Handlers.cs` | Event handling |

## Airport Database

Airport information is stored in CSV format in the `Data` directory.

The application requires airport ICAO codes, names, latitude and longitude.

The current CSV parser supports the two layouts used in the project: one containing 11 columns and another containing 12 columns.

If the structure of the CSV database changes, `AirportCsvLoader.ParseAirport()` may need to be updated to match the new field positions.

The application reads the airport database during startup.

## Modifying Calculations

The `Calculations` class contains two main methods.

`CalculateHarversineDistance()` calculates geographical distance between two coordinates in nautical miles.

`CalculateFlightTime()` calculates estimated duration using distance and ground speed.

When modifying these methods, the associated xUnit tests should be executed to check that the expected behaviour remains correct.

## File Export

`RouteExporter.Export()` creates an `Exports` directory if necessary and writes a formatted text file named `route.txt`.

The export uses `File.WriteAllText()`, which overwrites an existing file.

The export directory is based on the application's current working directory.

Changes to the report format should be made in `RouteExporter.cs`.

## Event Handling

AeroRoute contains two events:

- `RouteCalculated`, raised when route calculations are completed.
- `RouteExported`, raised after the flight-plan file has been successfully written.

The corresponding event handler methods are implemented in `Handlers.cs`.

Event subscriptions are established in `Program.cs`.

## Error Handling

AeroRoute uses exception handling to manage invalid input, file I/O failures and unexpected errors.

`ArgumentException` is used for invalid user input and missing airport codes.

`IOException` is used for file-related failures.

Other exceptions are handled by the final general exception handler.

## Running Automated Tests

From the solution directory, execute:

```text
dotnet test
```

The test suite uses xUnit and covers input validation, airport parsing and lookup, the airport model, distance calculations and flight time calculations.

**Latest developer-confirmed result:** 42 tests passed, 0 failed.

After modifying the application, run the relevant tests and perform a manual check of the affected functionality.

## Known Limitations

- The application processes one route per execution.
- Flight time is based on constant ground speed.
- The calculation does not consider operational flight routes.
- The export file is overwritten when a new flight plan is saved.
- Flight durations of 24 hours or more would require different output formatting.
- The CSV parser depends on the supported dataset structures.

## Future Improvements

Possible future improvements include a graphical interface, support for intermediate waypoints, more flexible export filenames and integration with flight simulation formats.

These features are outside the current college assessment scope.
