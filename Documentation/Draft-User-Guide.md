# AeroRoute — User Guide

## Introduction

AeroRoute is a console application that calculates an approximate direct flight distance and estimated flight time between two airports.

The application uses ICAO airport codes and a user-provided ground speed.

## System Requirements

- Windows, Linux or macOS with a compatible .NET 10 runtime
- Terminal or command-line interface
- Local airport CSV database supplied with the application

For development and running from source, the .NET 10 SDK is required.

## Starting the Application

Open a terminal in the `AeroRoute` project directory and execute:

```text
dotnet run
```

The application will display its title and request the departure ICAO code.

## Calculating a Route

1. Enter the four-letter ICAO code of the departure airport.
2. Enter the four-letter ICAO code of the arrival airport.
3. Enter a positive ground speed in knots.
4. Read the calculated route information displayed by the application.

For example, entering `EGLL`, `EGPD` and `250` produces approximately:

```text
Route: EGLL DCT EGPD
Departure: London Heathrow Airport
Arrival: Aberdeen International Airport
Distance: 349.41 NM
Estimated flight time: 01:24
```

ICAO codes are not case-sensitive. For example, `egll` and `EGLL` are both accepted.

## Exporting a Flight Plan

After calculating a route, AeroRoute displays:

```text
Export flight plan to TXT? (Y/N):
```

Enter `Y` to save the calculated route as a text file.

Enter `N` to finish without exporting.

The exported file is named `route.txt` and is stored in the `Exports` directory relative to the terminal's current working directory.

If an existing `route.txt` file is present, it will be overwritten.

## Error Messages

AeroRoute validates user input before performing calculations.

Examples of invalid input include:

- ICAO codes containing numbers or fewer/more than four letters.
- Airport codes that are not found in the database.
- Ground speeds of zero or less.
- Non-numeric ground speed input.

When an error occurs, the application displays an error message and exits. Restart the application to enter corrected information.

## Important Limitations

AeroRoute calculates a direct geographical distance, not a flight plan using airways or other navigation procedures.

The estimated time assumes a constant ground speed and does not account for wind, aircraft performance or operational constraints.

**AeroRoute is intended for educational and simulation purposes only.**
