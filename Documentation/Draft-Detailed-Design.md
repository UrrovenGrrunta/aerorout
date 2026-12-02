# AeroRoute — Detailed Design

**Project title:** AeroRoute  
**Programming language:** C#  
**Framework:** .NET 10  
**Application type:** Console Application

## 1. Project Overview

AeroRoute is a console-based application designed to calculate the approximate distance and flight time between two airports.

The user enters a departure ICAO code, an arrival ICAO code and a ground speed in knots. The application uses a local CSV airport database to retrieve the airport names and geographical coordinates.

The Haversine formula is used to calculate the shortest distance between the two geographical positions on the Earth's surface. Estimated flight time is then calculated using the distance and ground speed.

The user can optionally export the calculated flight plan to a text file.

## 2. Functional Requirements

The application must:

1. Allow the user to enter departure and arrival ICAO codes.
2. Validate the ICAO codes and convert them to uppercase.
3. Accept a positive ground speed in knots.
4. Read airport information from a CSV file.
5. Find both airports using their ICAO codes.
6. Calculate the direct distance between airports in nautical miles.
7. Calculate the estimated flight time.
8. Display the route, airport names, distance and flight time.
9. Allow the user to choose whether to export the flight plan to a TXT file.
10. Handle incorrect input and file-related errors.
11. Use event handlers to respond to successful route calculations and exports.

## 3. Program Structure

The application is divided into several components to separate responsibilities and make the code easier to maintain and test.

| Component | Responsibility |
|---|---|
| `Program.cs` | Controls the application workflow and console interface |
| `Models/Airport.cs` | Represents airport information |
| `Validators/Validators.cs` | Validates ICAO codes and ground speed |
| `Loaders/AirportCsvLoader.cs` | Reads and parses airport CSV records |
| `Services/AirportLookup.cs` | Finds airports using ICAO codes |
| `Calculations/Calculations.cs` | Calculates distance and estimated flight time |
| `Services/RouteExporter.cs` | Saves the calculated flight plan to a TXT file |
| `EventHandlers/Handlers.cs` | Contains methods that respond to calculation and export events |

This modular design allows the application logic to be tested independently of the console interface.

## 4. User Interface Design

AeroRoute uses a command-line interface. The user interacts with the program by entering information when prompted.

### 4.1 Main Interface

```text
-------------- AeroRoute --------------
Enter departure ICAO:
Enter arrival ICAO:
Enter ground speed (KT):
```

### 4.2 Route Results

Example using EGLL, EGPD and 250 KT:

```text
Route calculated successfully!
Route: EGLL DCT EGPD
Departure: London Heathrow Airport
Arrival: Aberdeen International Airport
Distance: 349.41 NM
Estimated flight time: 01:24
Export flight plan to TXT? (Y/N):
```

### 4.3 Export

If the user selects `Y`, the application saves the flight plan as a text file and displays a success message and the file location.

If the user selects `N`, the program finishes without creating a new export.

The current implementation also skips export for other responses.

### 4.4 Error Messages

The application displays error messages when invalid data is entered or an operation fails.

Expected input and file-related errors are displayed using the `PAN PAN PAN!` prefix.

Unexpected exceptions are displayed using the `MAYDAY MAYDAY MAYDAY!` prefix, followed by full exception information.

These prefixes are thematic elements of the application and do not represent actual aviation emergency procedures.

## 5. Program Algorithm

The main application follows this sequence:

1. Initialise the required classes.
2. Subscribe the two event handlers.
3. Load airport records from the CSV database.
4. Request the departure ICAO code.
5. Validate and normalise the departure ICAO.
6. Request the arrival ICAO code.
7. Validate and normalise the arrival ICAO.
8. Request ground speed.
9. Validate the ground speed.
10. Retrieve both airport objects from the dictionary.
11. Calculate the great-circle distance using Haversine.
12. Calculate estimated flight time.
13. Convert the time to `TimeSpan` and round it to the nearest minute.
14. Raise the `RouteCalculated` event.
15. Display the route information.
16. Ask the user whether to export the flight plan.
17. If the user enters `Y`, write the TXT file and raise the `RouteExported` event.
18. Finish execution.

If an exception occurs, the appropriate `catch` block displays an error message and the application exits.

## 6. Data Dictionary

The tables below identify the main variables and fields used by the application.

### 6.1 Main Program Variables

| Variable Name | Datatype | Scope | Description |
|---|---|---|---|
| `Loader` | `AirportCsvLoader` | Class-level static | Loads airport records from CSV |
| `Calculator` | `Calculations` | Class-level static | Performs distance and time calculations |
| `Lookup` | `AirportLookup` | Class-level static | Finds airports by ICAO |
| `RouteExporter` | `RouteExporter` | Class-level static | Saves flight plans to a text file |
| `Handlers` | `Handlers` | Class-level static | Provides event-handling methods |
| `path` | `string` | Local | Path to the airport CSV file |
| `airports` | `Dictionary<string, Airport>` | Local | Stores airport objects indexed by ICAO |
| `depIcao` | `string` | Local | Validated departure ICAO |
| `arrIcao` | `string` | Local | Validated arrival ICAO |
| `groundSpeed` | `double` | Local | User-entered ground speed in knots |
| `airportDep` | `Airport` | Local | Departure airport object |
| `airportArr` | `Airport` | Local | Arrival airport object |
| `distance` | `double` | Local | Great-circle distance in nautical miles |
| `flightTime` | `TimeSpan` | Local | Estimated flight duration rounded to minutes |
| `exportChoice` | `string?` | Local | User response to the export prompt |

### 6.2 Airport Model

| Property | Datatype | Scope | Description |
|---|---|---|---|
| `Icao` | `string` | Record property | Four-letter ICAO airport code |
| `Name` | `string` | Record property | Airport name |
| `Latitude` | `double` | Record property | Airport latitude in degrees |
| `Longitude` | `double` | Record property | Airport longitude in degrees |

### 6.3 Calculation Variables

| Variable Name | Datatype | Scope | Description |
|---|---|---|---|
| `depLat` | `double` | Parameter | Departure latitude |
| `depLon` | `double` | Parameter | Departure longitude |
| `arrLat` | `double` | Parameter | Arrival latitude |
| `arrLon` | `double` | Parameter | Arrival longitude |
| `radDepLat` | `double` | Local | Departure latitude converted to radians |
| `radDepLon` | `double` | Local | Departure longitude converted to radians |
| `radArrLat` | `double` | Local | Arrival latitude converted to radians |
| `radArrLon` | `double` | Local | Arrival longitude converted to radians |
| `deltaLat` | `double` | Local | Difference between latitudes in radians |
| `deltaLon` | `double` | Local | Difference between longitudes in radians |
| `R` | `double` | Local constant | Approximate Earth radius, 3440.07 NM |
| `a` | `double` | Local | Intermediate Haversine calculation |
| `c` | `double` | Local | Central angle between the airports |
| `distance` | `double` | Local | Calculated distance in nautical miles |
| `time` | `double` | Local | Estimated duration in decimal hours |

### 6.4 CSV and Export Variables

| Variable Name | Datatype | Scope | Description |
|---|---|---|---|
| `file` | `string[]` | Local | CSV lines loaded into memory |
| `line` | `string` | Parameter / iteration variable | A single CSV record |
| `columns` | `string[]` | Local | Parsed fields from a CSV record |
| `offset` | `int` | Local | Adjusts field indices for the supported CSV layouts |
| `airport` | `Airport` | Local | Parsed airport record |
| `airportDictionary` | `Dictionary<string, Airport>` | Local | Airport collection indexed by ICAO |
| `content` | `string` | Local | Formatted text of the exported flight plan |
| `path` | `string` | Local / parameter | File location for input or output |

## 7. Functions

| Function / Method | Description |
|---|---|
| `Main(string[] args)` | Controls the application workflow, user input, calculations, output, events and error handling |
| `ValidateIcao(string? icao)` | Validates an ICAO code and returns its uppercase form |
| `ValidateGroundSpeed(string? speed)` | Validates ground speed and returns a positive `double` |
| `LoadAirportCsv(string path)` | Reads a CSV file and returns an array of lines |
| `ParseAirport(string line)` | Parses a CSV row and returns an `Airport` object |
| `LoadAirports(string path)` | Reads and parses airport records into a dictionary |
| `GetAirport(Dictionary<string, Airport> airports, string? icao)` | Validates an ICAO code and returns the matching airport |
| `CalculateHarversineDistance(double depLat, double depLon, double arrLat, double arrLon)` | Calculates direct geographical distance in NM |
| `CalculateFlightTime(double distanceNm, double groundSpeed)` | Returns estimated flight duration in decimal hours |
| `Export(Airport depAirport, Airport arrAirport, double distance, double groundSpeed, TimeSpan flightTime)` | Writes the flight plan to a TXT file and returns its path |
| `OnRouteCalculated(object? sender, EventArgs e)` | Displays a message when route calculation is complete |
| `OnRouteExported(object? sender, EventArgs e)` | Displays a message after successful file export |

## 8. Calculation Algorithms

### 8.1 Haversine Distance

The application uses the Haversine formula to calculate the approximate shortest distance between two points on the Earth's surface.

The algorithm:

1. Validates the geographical coordinates.
2. Converts latitude and longitude from degrees into radians.
3. Calculates the differences between the coordinates.
4. Calculates the Haversine value.
5. Uses the Earth's approximate radius of 3440.07 NM to calculate distance.

The calculation returns a `double` representing distance in nautical miles.

### 8.2 Flight Time

The flight time calculation divides distance by ground speed:

**Flight time (hours) = Distance (NM) / Ground speed (KT)**

For example:

349.41 NM / 250 KT = 1.39764 hours.

This corresponds to approximately 1 hour and 24 minutes.

The value is converted to a `TimeSpan`, rounded to the nearest minute and displayed in `HH:MM` format.

## 9. Event Handling

The application implements two C# events using the standard `EventHandler` delegate.

### RouteCalculated

Declared in `Program.cs`.

After the route distance and flight time have been calculated, the program raises `RouteCalculated`.

The subscribed `OnRouteCalculated()` handler displays a success message.

### RouteExported

Declared in `RouteExporter.cs`.

After the file has been successfully written, the exporter raises `RouteExported`.

The subscribed `OnRouteExported()` handler informs the user that the export completed.

Both handlers are stored in `EventHandlers/Handlers.cs`.

The events and subscriptions separate notifications from the code performing the operations.

## 10. Error Handling

The application uses `try/catch` blocks to handle errors.

| Exception Type | Handling |
|---|---|
| `ArgumentException` | Displays an invalid-input message |
| `IOException` | Displays a file input/output error |
| `Exception` | Displays an unexpected-error message with exception details |

The application finishes after displaying an error, rather than requesting the same information again.

This keeps the console workflow straightforward.

## 11. Standard Libraries and Programming Constructs

The application uses standard .NET functionality including:

- `System` — console input/output, mathematics, `TimeSpan`, events and exception types.
- `System.IO` — reading CSV files, creating directories and writing text files.
- `System.Collections.Generic` — storing airport records using `Dictionary<TKey, TValue>`.
- `Microsoft.VisualBasic.FileIO` — parsing CSV fields, including quoted values containing commas.
- `System.Linq` — skipping the CSV header while processing records.

The implementation also demonstrates conditional statements (`if`), repetition (`foreach`), arithmetic and Boolean operators, arrays, method parameters, return values and exception handling.

## 12. Design Limitations

AeroRoute is designed for educational and simulation use.

The application calculates direct great-circle distances and assumes a constant ground speed. It does not calculate airways, flight procedures, weather conditions or aircraft performance.

The console application processes one route per execution.

The current `TimeSpan` display uses the hour component within a 24-hour period. Flight durations of 24 hours or more would require different formatting.

The export path is based on the current working directory, so its absolute location depends on where the application is launched.

These limitations are accepted within the current project scope.
