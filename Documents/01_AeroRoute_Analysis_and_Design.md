# AeroRoute — Analysis and Design

## Application overview
AeroRoute is a C#/.NET 10 console application that calculates direct great-circle distance in nautical miles and estimated flight time between two airports. Users enter four-letter ICAO codes and ground speed in knots (KT). Airport coordinates are loaded from a CSV dataset. Results can be exported to TXT. This is an educational and flight-simulation utility, not an operational navigation tool.

## Potential users
Aviation enthusiasts, flight-simulator users and students who need a simple airport-to-airport route estimate.

## Requirements
| ID | Requirement |
|---|---|
| R1 | Enter departure and arrival ICAO codes. |
| R2 | Enter positive ground speed in KT. |
| R3 | Validate inputs and report invalid or unknown airports. |
| R4 | Look up airport names and coordinates from CSV. |
| R5 | Display direct distance (NM) and estimated time (HH:MM). |
| R6 | Optionally export route to TXT. |
| R7 | Repeat calculations using a do-while loop. |
| R8 | Display a welcome introduction and ICAO examples. |

## Project methodology
A small waterfall-style approach is suitable because inputs, outputs and calculation steps can be specified beforehand: analysis, design, implementation, testing and submission. The lecturer's feedback prompted revisions to repeat-run behaviour and documentation. This is a description of the approach, not a claim that every phase was formally documented when performed.

## Development and runtime requirements
A computer with a C#/.NET development environment, source code, airport CSV dataset, console input/output, and a compatible .NET runtime. The project targets .NET 10. The calculations require no internet access after the files are available.

## Functional design
1. Show welcome panel and sample ICAO codes (EGPD, EGPH, EGLL).
2. Load the airport CSV into an in-memory dictionary once.
3. Prompt for departure ICAO, arrival ICAO and ground speed.
4. Validate input and retrieve airport records.
5. Calculate Haversine great-circle distance in NM.
6. Calculate distance divided by speed and round time to whole minutes.
7. Display route, airport names, distance and flight time.
8. Offer optional export to Exports/route.txt.
9. Display errors where appropriate and ask Continue? (Y/N).
10. Repeat unless the response is N/n.

## User interface
The application has a framed introduction, console prompts, framed calculation results, optional TXT export, and a Continue? prompt. Any answer other than N/n continues by design.

## Algorithm flowchart

~~~mermaid
flowchart TD
    A([Start]) --> B[Display introduction]
    B --> C[Load CSV once]
    C --> D{CSV loaded?}
    D -- No --> E[Display error and exit]
    D -- Yes --> F[Read ICAO codes and speed]
    F --> G{Valid input and airports?}
    G -- No --> H[Display error]
    G -- Yes --> I[Calculate distance and flight time]
    I --> J[Display route results]
    J --> K{Export TXT?}
    K -- Yes --> L[Write route.txt]
    K -- No --> M[Ask Continue?]
    L --> M
    H --> M
    M --> N{Input N?}
    N -- No --> F
    N -- Yes --> O([End])
~~~

*Figure 1. Intended final workflow. Verify that the final build stops after a CSV loading error.*

## Data model
| Item | Type | Purpose |
|---|---|---|
| airports | Dictionary<string, Airport> | Maps ICAO codes to airport records. |
| depIcao / arrIcao | string | Validated airport identifiers. |
| groundSpeed | double | Speed in KT. |
| distance | double | Direct distance in NM. |
| flightTime | TimeSpan | Rounded flight duration. |
| Airport | Class | ICAO, name, latitude, longitude. |

## Main functions and modules
| Component | Responsibility |
|---|---|
| AirportCsvLoader | Load CSV into dictionary. |
| Validators.ValidateIcao | Validate and normalise ICAO. |
| Validators.ValidateGroundSpeed | Validate positive finite speed. |
| AirportLookup.GetAirport | Retrieve airport or throw for unknown ICAO. |
| Calculations.CalculateHarversineDistance | Calculate great-circle distance. |
| Calculations.CalculateFlightTime | Calculate time from distance and speed. |
| RouteExporter.Export | Write TXT flight plan. |
| Program.Main | Handle console workflow, errors and repetition. |

## Screenshot evidence
**[СКРИНШОТ 1 — ВСТАВИТЬ СЮДА]** Покажи стартовое приветствие и примеры EGPD, EGPH, EGLL.

**[СКРИНШОТ 2 — ВСТАВИТЬ СЮДА]** Введи EGPD, EGPH, 250 KT. Покажи рассчитанные расстояние и время.

**[СКРИНШОТ 3 — ВСТАВИТЬ СЮДА]** Ответь Y на Continue? и покажи следующий запрос ICAO без перезапуска.

Use actual screenshots from the final build.