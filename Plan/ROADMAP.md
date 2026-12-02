# AeroRoute — Development Roadmap

**Status:** Core CLI implemented; assessment evidence and final checks pending  
**Primary branch:** `main`  
**Version target:** v1.0

AeroRoute is an independent C#/.NET project for estimating direct flight distance and time between airports, with optional TXT export. The earlier Python flight-planning project is only a functional reference, not a code port.

## Agreed scope

- User enters departure ICAO, arrival ICAO, and ground speed (KT).
- ICAO input is normalized to uppercase, validated as four A–Z letters, and checked against the local airport database.
- Airport records are loaded from CSV into a dictionary of typed `Airport` values.
- Haversine calculates great-circle distance in NM; flight time is distance / ground speed.
- CLI displays `DEP DCT ARR`, airport names, NM (two decimals), and HH:MM rounded to the nearest minute.
- User chooses whether to export the result to a text file.
- Errors produce readable messages and the CLI exits; re-prompting is not required.
- Two events notify subscribed handlers: `RouteCalculated` and `RouteExported`.

## Implementation checklist

### Phase 0 — Foundations and planning

- [x] Agree on CLI scope and constraints.
- [x] Establish `main` and archive the earlier implementation in `legacy`.
- [x] Add README and .gitignore.
- [x] Set up .NET 10 application and xUnit test project.
- [x] Review assessment programming checklist against the implementation.
- [ ] Complete college requirements analysis, interface design, detailed design, data dictionary, and algorithm descriptions.
- [ ] Confirm with lecturer that the two custom C# events are accepted as the required event handlers, if not already confirmed.

### Phase 1 — Airport input and data

- [x] Implement ICAO validation and normalization.
- [x] Implement positive, finite ground-speed validation.
- [x] Define typed `Airport` record.
- [x] Read CSV files and parse quoted CSV fields.
- [x] Support the 11-column test CSV and 12-column main CSV layouts.
- [x] Load airports into a dictionary and look up by normalized ICAO.
- [x] Add tests for validators, model, CSV parsing/loading, and lookup.

### Phase 2 — Calculations

- [x] Implement Haversine great-circle distance in NM.
- [x] Implement flight-time calculation with input validation.
- [x] Display distance to two decimal places.
- [x] Round duration to the nearest minute and display as HH:MM.
- [x] Add automated calculation tests.

### Phase 3 — Console workflow and errors

- [x] Prompt for departure ICAO, arrival ICAO, and ground speed.
- [x] Validate inputs and look up both airports.
- [x] Calculate and display a direct route, distance, and duration.
- [x] Handle invalid input, I/O errors, and unexpected exceptions through `try/catch`.
- [x] Manually verify a successful CLI calculation.
- [ ] Capture final success/error-case screenshots and document run results.

### Phase 4 — Export and events

- [x] Prompt the user to choose optional TXT export (Y/N).
- [x] Write route, airport names, distance, speed, and duration to TXT.
- [x] Create the export directory if missing; overwrite an earlier export.
- [x] Raise `RouteCalculated` after completing calculations.
- [x] Raise `RouteExported` after successfully writing the report.
- [x] Subscribe two handlers and manually verify their messages.
- [ ] Correct the directory typo `xports` to the intended `Exports` in `RouteExporter.cs`.
- [ ] Add/check explicit exported-content and file-failure test evidence.
- [ ] Decide whether to exclude the generated flight-plan file from version control.

### Phase 5 — College assessment and release

- [x] Implement modular classes, methods with parameters and returns, operators, selection/repetition, arrays, standard libraries, and file input/output.
- [x] Implement exception handling and two event handlers.
- [ ] Run the complete `dotnet test` suite after the latest changes and record the outcome.
- [ ] Complete assessment test strategy, test cases, test logs, and error logs.
- [ ] Complete usability test, record real results, and write recommendations.
- [ ] Complete maintenance and user documentation, UI design, detailed design, and evidence screenshots.
- [ ] Check every assessment checklist item and finalise the submission.

## Known limitations and follow-ups

- The current TXT path is relative to the working directory; `dotnet run` from inside `AeroRoute/` puts the output there.
- `TimeSpan` formatting using `hh:mm` wraps its hour component after 24 hours. Normal short routes are unaffected, but longer durations need different formatting.
- Answers other than `Y` currently skip export (there is no separate Y/N validation loop).
- Direct-distance and constant-speed estimates are not a substitute for actual navigation planning.

## Working rules

1. Work on one scoped task at a time.
2. Implement first, then test the feature and review real bugs.
3. Keep architecture simple and proportional to the college requirements.
4. Make coherent commits for completed work.
5. Do not invent test runs, usability results, or error-log entries.

## Beyond v1.0 — Backlog only

These are **not** required for the college submission:

- GUI.
- Microsoft Flight Simulator `.pln` import/export.
- Waypoints, airways, SIDs/STARs, wind, altitude, and aircraft-performance calculations.
- SimBrief or other service integration.

**Safety note:** AeroRoute is for education/simulation, not real-world flight operations.
