using AeroRoute.Calculations;
using AeroRoute.Models;
using AeroRoute.Services;

namespace AeroRoute;

public class Program
{
    private static readonly Loaders.AirportCsvLoader Loader = new();
    private static readonly Calculations.Calculations Calculator = new();
    private static readonly Services.AirportLookup Lookup = new();
    private static readonly Services.RouteExporter RouteExporter = new();
    private static readonly EventHandlers.Handlers Handlers = new();

    // Notifies subscribed handlers when the distance and flight time are ready.
    public static event EventHandler? RouteCalculated;

    public static void Main(string[] args)
    {
        Console.WriteLine(
            "+------------------------------------------------------------+\n" +
            "|                         AeroRoute                          |\n" +
            "+------------------------------------------------------------+\n" +
            "| Welcome to AeroRoute!                                      |\n" +
            "|                                                            |\n" +
            "| Calculate flight distance and time using four-letter       |\n" +
            "| ICAO airport codes and ground speed in knots (KT).         |\n" +
            "|                                                            |\n" +
            "| Examples:                                                  |\n" +
            "|   EGPD - Aberdeen Airport                                  |\n" +
            "|   EGPH - Edinburgh Airport                                 |\n" +
            "|   EGLL - London Heathrow Airport                           |\n" +
            "|                                                            |\n" +
            "| Enter departure ICAO, arrival ICAO, and speed to start.    |\n" +
            "+------------------------------------------------------------+\n"
        );

        // Read airport data from the build output folder, where the CSV is copied.
        Dictionary<string, Airport> airports = new();
        try
        {
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "airports_cleared.csv");
            airports = Loader.LoadAirports(path);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"MAYDAY MAYDAY MAYDAY!\nUnexpected Error:\n{ex}");
        }

        string continuE;
        do
        {
            try
            {
                // Register both event handlers before any route operations begin.
                RouteCalculated += Handlers.OnRouteCalculated;
                RouteExporter.RouteExported += Handlers.OnRouteExported;

                Console.WriteLine("-------------- AeroRoute --------------");
                string depIcao, arrIcao;
                double groundSpeed;

                Console.Write("Enter departure ICAO: ");
                depIcao = Validators.ValidateIcao(Console.ReadLine());
                Console.Write("Enter arrival ICAO: ");
                arrIcao = Validators.ValidateIcao(Console.ReadLine());

                Console.Write("Enter ground speed (KT): ");
                groundSpeed = Validators.ValidateGroundSpeed(Console.ReadLine());

                // Resolve validated ICAO codes into airport records with coordinates.
                Airport airportDep = Lookup.GetAirport(airports, depIcao);
                Airport airportArr = Lookup.GetAirport(airports, arrIcao);

                double distance = Calculator.CalculateHarversineDistance(
                    depLat: airportDep.Latitude,
                    depLon: airportDep.Longitude,
                    arrLat: airportArr.Latitude,
                    arrLon: airportArr.Longitude);

                TimeSpan flightTime = TimeSpan.FromHours(
                    Calculator.CalculateFlightTime(distance, groundSpeed)
                );
                // Round to a full minute before displaying the estimated HH:MM time.
                flightTime = TimeSpan.FromMinutes(
                    Math.Round(flightTime.TotalMinutes, MidpointRounding.AwayFromZero)
                );

                // Raise the calculation event only after both calculations succeed.
                RouteCalculated?.Invoke(null, EventArgs.Empty);

                Console.WriteLine(
                    "+------------------------------------------------------------+\n" +
                    $"| {$"Route: {airportDep.Icao} DCT {airportArr.Icao}",-58} |\n" +
                    $"| {$"Departure: {airportDep.Name}",-58} |\n" +
                    $"| {$"Arrival: {airportArr.Name}",-58} |\n" +
                    $"| {$"Distance: {distance:F2} NM",-58} |\n" +
                    $"| {$"Estimated flight time: {flightTime:hh\\:mm}",-58} |\n" +
                    "+------------------------------------------------------------+"
                );

                Console.Write("Export flight plan to TXT? (Y/N): ");
                string? exportChoice = Console.ReadLine();

                // Export only when the user explicitly enters Y (case-insensitive).
                if (exportChoice?.Trim().Equals("Y", StringComparison.OrdinalIgnoreCase) == true)
                {
                    Console.WriteLine($"Route exported to: {RouteExporter.Export(airportDep, airportArr, distance, groundSpeed, flightTime)}");
                }
            }
            // Show a readable error and exit rather than repeating the input prompts.
            catch (ArgumentException ex)
            {
                Console.WriteLine($"PAN PAN PAN!\nInvalid input:\n{ex}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"PAN PAN PAN!\nI/O Error:\n{ex}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"MAYDAY MAYDAY MAYDAY!\nUnexpected Error:\n{ex}");
            }

            Console.Write("Continue? (Y/N)");
            continuE = Console.ReadLine()?.ToLower() ?? string.Empty;
        }
        while (continuE != "n");
    }
}
