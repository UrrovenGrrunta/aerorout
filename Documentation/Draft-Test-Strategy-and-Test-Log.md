# AeroRoute — Test Strategy and Test Log

**Project title:** AeroRoute  
**Candidate:** [Student name]  
**Testing framework:** xUnit  
**Test date:** 2 December 2026

## 1. Test Strategy

All testing is carried out by the developer during the development of AeroRoute. The application is tested after individual components are implemented and again after changes are made to existing functionality.

The testing process uses automated unit tests, integration tests and manual testing.

**Unit testing** is used to verify individual methods, including ICAO validation, ground speed validation, distance calculation and flight time calculation. Tests include valid inputs, invalid inputs and boundary values.

**Integration testing** checks whether components work together correctly. This includes reading airport information from CSV files, converting CSV records into Airport objects and looking up airports by ICAO code.

**Manual testing** is used to check the console interface, the route calculation workflow, file export and event handlers. The program is run with airport codes and a ground speed to verify that the displayed information is correct.

**Regression testing** is performed after changes to the code to ensure that previously working functionality has not been affected.

For automated tests, the expected results are compared with the actual results using xUnit assertions. Failed tests are investigated, corrected and executed again.

The final automated test run completed successfully:

- Total tests: 42
- Passed: 42
- Failed: 0
- Skipped: 0

## 2. Test Log

The following entries summarise test cases implemented in the xUnit test suite. All 42 automated test cases passed in the final run.

| Subroutine name | Test case | Test data | Expected result | Actual result | Comments |
|---|---|---|---|---|---|
| ValidateIcao | Lowercase ICAO | `egpd` | Returns `EGPD` | Pass | Uppercase conversion works |
| ValidateIcao | Mixed case ICAO | `EgLl` | Returns `EGLL` | Pass | Normalisation works |
| ValidateIcao | Leading/trailing spaces | ` EGPH ` | Returns `EGPH` | Pass | Whitespace removed |
| ValidateIcao | Too few characters | `egl` | Throws `ArgumentException` | Pass | Invalid length rejected |
| ValidateIcao | Too many characters | `UKBBB` | Throws `ArgumentException` | Pass | Invalid length rejected |
| ValidateIcao | Invalid character | `EG1D` | Throws `ArgumentException` | Pass | Digits rejected |
| ValidateIcao | Empty ICAO | Empty string | Throws `ArgumentException` | Pass | Invalid input rejected |
| ValidateGroundSpeed | Valid speed | `250` | Returns `250.0` | Pass | Numeric conversion works |
| ValidateGroundSpeed | Decimal speed | `0.5` | Returns `0.5` | Pass | Positive decimal accepted |
| ValidateGroundSpeed | Zero speed | `0` | Throws `ArgumentException` | Pass | Zero rejected |
| ValidateGroundSpeed | Negative speed | `-50` | Throws `ArgumentException` | Pass | Negative values rejected |
| ValidateGroundSpeed | Non-numeric input | `abc` | Throws `ArgumentException` | Pass | Invalid input rejected |
| ValidateGroundSpeed | Non-finite input | `NaN`, `Infinity` | Throws `ArgumentException` | Pass | Non-finite values rejected |
| ParseAirport | Parse valid CSV record | EGPD airport record | Correct Airport properties | Pass | ICAO, name and coordinates verified |
| LoadAirportCsv | Read test dataset | `airports_test.csv` | Returns 5 lines including header | Pass | CSV file read successfully |
| LoadAirports | Load airport dictionary | `airports_test.csv` | Returns 4 airports | Pass | Header excluded |
| GetAirport | Valid ICAO lookup | `EGPD` | Returns Aberdeen International Airport | Pass | Dictionary lookup works |
| GetAirport | Lowercase ICAO lookup | `egph` | Returns Edinburgh Airport | Pass | Input normalisation works |
| GetAirport | Unknown airport | `ZZZZ` | Throws `ArgumentException` | Pass | Missing airport rejected |
| CalculateHarversineDistance | Identical coordinates | `(0, 0)` to `(0, 0)` | `0 NM` | Pass | Zero-distance calculation |
| CalculateHarversineDistance | Known coordinates | `(0, 0)` to `(0, 1)` | Approximately `60.04 NM` | Pass | Distance calculation verified |
| CalculateHarversineDistance | Invalid coordinates | Latitude outside valid range | Throws `ArgumentException` | Pass | Invalid coordinates rejected |
| CalculateFlightTime | Valid calculation | `6000 NM`, `200 KT` | `30` hours | Pass | Time calculation verified |
| CalculateFlightTime | Zero distance | `0 NM`, `200 KT` | `0` hours | Pass | Zero-distance calculation |
| CalculateFlightTime | Negative distance | `-2000 NM`, `250 KT` | Throws `ArgumentException` | Pass | Negative distance rejected |

*The table summarises the automated suite; it does not list all 42 individual test cases separately.*

## 3. Manual Testing

The console application was also checked manually using the following route:

**Departure:** EGLL  
**Arrival:** EGPD  
**Ground speed:** 250 KT

Expected output:

- Route: `EGLL DCT EGPD`
- Departure: London Heathrow Airport
- Arrival: Aberdeen International Airport
- Distance: `349.41 NM`
- Estimated flight time: `01:24`

**Observed result:** The application displayed the expected route information.

File export was also manually verified during development. A text file was successfully created and contained the expected route details.

The `RouteCalculated` and `RouteExported` event handlers were checked during program execution, and both success messages appeared.

## 4. Testing Summary

The final automated test run completed with 42 successful tests and no failures.

Testing covered input validation, airport data loading, object creation, airport lookup, distance calculations and flight time calculations.

Manual checks additionally confirmed that the console application could calculate a route, display the results, export them to a text file and execute both event handlers.

The results indicate that the implemented functionality is working correctly for the tested scenarios. Further manual testing and usability testing will be documented separately as part of the final assessment.
