# AeroRoute — Error Log

**Project title:** AeroRoute  
**Development environment:** C#, .NET 10, Visual Studio / VS Code  
**Testing framework:** xUnit  
**Final automated test result:** 42 passed, 0 failed

## Error Log

| Error ID | Component | Error / Problem | Cause | Solution | Status |
|---|---|---|---|---|---|
| ERR-001 | AirportCsvLoader | `FormatException` when loading airport data | The main CSV dataset contained an additional `type` column, causing the parser to read an airport name as a numerical coordinate | Updated the parser to account for the different CSV column positions | Resolved |
| ERR-002 | Program.cs | `IndexOutOfRangeException` when entering ICAO codes | `ParseAirport()` was incorrectly called with an ICAO code instead of a complete CSV record | Replaced direct parsing calls with `AirportLookup.GetAirport()` | Resolved |
| ERR-003 | AirportCsvLoader | Incorrect airport names when parsing the test dataset | The airport name index did not account for the difference between the 11-column and 12-column CSV formats | Updated the name field index to use the calculated column offset | Resolved |
| ERR-004 | RouteExporter | Exported file contained only the last line | Multiple calls to `File.WriteAllText()` overwrote the existing contents of the file | Changed the export logic to use a single `File.WriteAllText()` call containing the complete flight plan | Resolved |
| ERR-005 | RouteExporter | Export could fail when the destination folder did not exist | The file-writing operation did not create missing parent directories | Added `Directory.CreateDirectory()` before writing the file | Resolved |
| ERR-006 | RouteExporter | Exported file appeared in an unexpected directory | `AppContext.BaseDirectory` pointed to the application output directory rather than the intended project working directory | Changed the export path to use `Directory.GetCurrentDirectory()` | Resolved |

## Error Investigation and Resolution

### ERR-001 — Incorrect CSV column positions

During integration testing, AeroRoute produced a `FormatException` while reading the airport database. The error message indicated that the program was attempting to convert the text `Total RF Heliport` into a `double`.

Investigation showed that the main dataset contained an additional column compared with the test dataset. The parser therefore read incorrect fields.

The parsing logic was updated to handle the column offset. This allowed airport names and geographical coordinates to be extracted from both supported CSV layouts.

### ERR-002 — Incorrect use of ParseAirport()

During a manual CLI test using `EGPD`, `EGLL` and a ground speed of `250 KT`, the program produced an `IndexOutOfRangeException`.

The issue occurred because the program passed an ICAO code directly into `ParseAirport()`, which expected an entire CSV record.

The program was corrected to use the existing `AirportLookup.GetAirport()` method to retrieve the appropriate airport objects from the loaded dictionary.

After the change, the program successfully calculated and displayed flight information.

### ERR-003 — Incorrect airport name index

During code review, the airport name field was found to use a fixed column index, although the parser supported two CSV formats.

This could cause the test dataset to return a coordinate value instead of the airport name.

The field index was corrected to use the same offset calculation as the ICAO and coordinate fields.

The final automated test suite passed after the correction.

### ERR-004 — File contents overwritten

During development of the text export feature, multiple calls to `File.WriteAllText()` were used to save individual lines.

However, each call overwrote the existing file contents. This meant that earlier flight-plan information would be lost.

The exporter was refactored to construct the full report using an interpolated multiline string and write it using one `File.WriteAllText()` call.

The exported file was subsequently inspected and confirmed to contain the expected flight-plan information.

### ERR-005 — Export directory creation

The initial exporter implementation did not ensure that the destination directory existed before attempting to save the file.

To address this, `Directory.CreateDirectory()` was added before the file-writing operation.

This ensures that the required export directory exists before the flight plan is saved.

### ERR-006 — Unexpected export file location

During manual testing, the exported file was not found in the expected project directory.

The cause was the use of `AppContext.BaseDirectory`, which referred to the compiled application's output directory.

The path was changed to use `Directory.GetCurrentDirectory()`, matching the intended location for the current method of running AeroRoute.

A subsequent manual test confirmed that the file was created in the expected location.

## Final Evaluation

The development process included debugging CSV parsing, airport lookup and file output functionality.

Exceptions and observed program behaviour were used to identify the causes of errors. Corrections were made to the relevant components, followed by further testing.

The final xUnit run completed with **42 passed tests and 0 failed tests**.

The error log demonstrates how problems were identified, investigated and corrected during development.

*Draft review note: ERR-003 was identified during code review rather than from a crash. ERR-005 documents a potential failure corrected before a confirmed failed run.*
