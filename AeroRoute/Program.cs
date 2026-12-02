using AeroRoute.Calculations;
using AeroRoute.Models;
using AeroRoute.Services;
using System;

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
       try
        {
            // Register both event handlers before any route operations begin.
            RouteCalculated += Handlers.OnRouteCalculated;
            RouteExporter.RouteExported += Handlers.OnRouteExported;

            // Read airport data from the build output folder, where the CSV is copied.
            string path = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "airports_cleared.csv");
            Dictionary<string, Airport> airports = Loader.LoadAirports(path);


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
            Console.WriteLine($"Route: {airportDep.Icao} DCT {airportArr.Icao}");

            Console.WriteLine($"Departure: {airportDep.Name}");
            Console.WriteLine($"Arrival: {airportArr.Name}");

            Console.WriteLine($"Distance: {distance:F2} NM");

            Console.WriteLine($"Estimated flight time: {flightTime:hh\\:mm}");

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
            Console.WriteLine($"PAN PAN PAN!\nInvalid input: {ex.Message}");
        }

        catch (IOException ex)
        {
            Console.WriteLine($"PAN PAN PAN!\nI/O Error: {ex.Message}");
        }

        catch (Exception ex)
        {
            Console.WriteLine($"MAYDAY MAYDAY MAYDAY!\nUnexpected Error:\n{ex}");
        }
           

    }
}
