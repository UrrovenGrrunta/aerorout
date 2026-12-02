# AeroRoute

AeroRoute is a small C#/.NET console application for estimating a direct flight between two airports. It is being developed for a college software-development practical assessment.

## What it does

- Accepts departure and arrival ICAO codes (four Latin letters, case-insensitive).
- Loads airport names and coordinates from a local CSV database.
- Looks up airports by ICAO code.
- Calculates great-circle distance using the Haversine formula, in nautical miles (NM).
- Estimates flight duration from distance and the user's ground speed in knots (KT).
- Displays the direct route, airport names, distance (two decimal places), and estimated flight time (HH:MM, rounded to the nearest minute).
- Offers optional export of the flight plan to a text file (Y/N).
- Handles invalid ICAO/speed inputs and file I/O errors with readable console messages.
- Uses two C# events and their handlers: `RouteCalculated` and `RouteExported`.

## Requirements

- .NET 10 SDK
- No network connection or external flight-planning service is required at runtime.

## Run

From the repository root:

```powershell
cd AeroRoute
dotnet run
```

Sample interaction (direct great-circle calculation, not an operational flight plan):

```text
-------------- AeroRoute --------------
Enter departure ICAO: egll
Enter arrival ICAO: egpd
Enter ground speed (KT): 250
Route calculated successfully!
Route: EGLL DCT EGPD
Departure: London Heathrow Airport
Arrival: Aberdeen International Airport
Distance: 349.41NM
Estimated flight time: 01:24
Export flight plan to TXT? (Y/N): Y
Route exported successful!
Route exported to: ...
```

Choose `Y` to export; `N` skips export. Other answers currently also skip export. The file is overwritten on subsequent exports.

**Export location:** The exporter saves relative to the *current working directory*, not the source-file location. With the commands above, the current implementation writes to `AeroRoute/xports/route.txt`. The folder name `xports` is a known typo in the current source and is listed for correction in the roadmap. Running from a different directory changes the destination.

The airport CSV files are copied to the application output directory by the project configuration; the program reads `Data/airports_cleared.csv` from `AppContext.BaseDirectory`.

## Project structure

- `AeroRoute/Program.cs` — console interaction, orchestration, errors, and the route-calculated event.
- `AeroRoute/Models/Airport.cs` — airport record.
- `AeroRoute/Validators/Validators.cs` — ICAO and speed validation.
- `AeroRoute/Loaders/AirportCsvLoader.cs` — CSV reading and parsing.
- `AeroRoute/Services/AirportLookup.cs` — airport lookup by ICAO.
- `AeroRoute/Calculations/Calculations.cs` — distance and flight-time calculations.
- `AeroRoute/Services/RouteExporter.cs` — flight-plan TXT export and route-exported event.
- `AeroRoute/EventHandlers/Handlers.cs` — event handlers for calculation and export.
- `AeroRoute.Tests/` — xUnit tests.
- `Data/` — airport CSV datasets.
- `Plan/ROADMAP.md` — implementation progress and remaining assessment work.

## Tests

From the repository root:

```powershell
dotnet test
```

The repository contains xUnit tests for validators, CSV loading/parsing, airport lookup, the airport model, and calculations. TXT export and full CLI behaviour still need explicit test evidence. The result of the latest test run is not asserted here.

## Current status

The core console route workflow, optional export, error handling, and two event handlers are implemented. Final regression testing, assessment documents, test/error logs, usability testing, and screenshots are still to be completed. See the [roadmap](Plan/ROADMAP.md) for details.

The earlier experimental implementation remains in the [`legacy` branch](https://github.com/UrrovenGrrunta/aerorout/tree/legacy).

## Limitations

AeroRoute computes direct geographical distance at a constant ground speed. It does not account for airways, procedures, airspace restrictions, wind, or aircraft performance. Its time display uses a 24-hour `TimeSpan` hour component, so durations of 24 hours or more would require adjusted formatting.

**AeroRoute is an educational/simulation tool. It must not be used for real-world flight navigation or operations.**
