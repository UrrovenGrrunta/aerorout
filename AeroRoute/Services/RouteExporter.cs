using System;
using AeroRoute.Models;


namespace AeroRoute.Services
{
    internal class RouteExporter
    {
        // Raised after the flight plan has been written successfully.
        public event EventHandler? RouteExported;
        public string Export(Airport depAirport, Airport arrAirport, double distance, double groundSpeed, TimeSpan flightTime)
        {
           // Save relative to the terminal's working directory, not the build folder.
           string path = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Exports",
                "route.txt"
            );

            Directory.CreateDirectory(
                    Path.GetDirectoryName(path)!
                );
            string content = $"""
                    -------------- AeroRoute --------------
                    ------ Beginning of Flight Plan -------
                    Route: {depAirport.Icao} DCT {arrAirport.Icao}
                    Departure: {depAirport.Name}
                    Arrival: {arrAirport.Name}
                    Distance: {distance:F2} NM
                    Ground speed: {groundSpeed:F2} KT
                    Estimated flight time: {flightTime:hh\:mm}
                    -------- End of Flight Plan -----------
                    """;

            // One write preserves the complete report and replaces an earlier export.
            File.WriteAllText(path, content);
            RouteExported?.Invoke(this, EventArgs.Empty);

            return path;
        }
    }
}
