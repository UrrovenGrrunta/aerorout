using AeroRoute.Models;
using System;
using System.IO;
using System.Linq;
using Microsoft.VisualBasic.FileIO;

namespace AeroRoute.Loaders
{
    public class AirportCsvLoader
    {
        // Read all source lines; the header is excluded when creating the dictionary.
        public string[] LoadAirportCsv(string path)
        {
            string[] file = File.ReadAllLines(path);
            return file;
        }
        public Airport ParseAirport(string line)
        {
            // CSV fields can contain commas inside quotes (e.g. "Ingliston, Edinburgh").
            // TextFieldParser preserves those fields instead of splitting them apart.
            using var reader = new StringReader(line);
            using var parser = new TextFieldParser(reader);

            parser.SetDelimiters(",");
            parser.HasFieldsEnclosedInQuotes = true;

            string[] columns = parser.ReadFields()
                ?? throw new FormatException("Invalid CSV row.");

            // The main CSV has an extra 'type' column; adjust the field indices.
            int offset = columns.Length == 12 ? 1 : 0;

            Airport airport = new Airport(
                Icao: columns[9 + offset],
                Name: columns[2 + offset],
                Latitude: double.Parse(columns[3 + offset]),
                Longitude: double.Parse(columns[4 + offset])
            );

            return airport;
        }
        public Dictionary<string, Airport> LoadAirports(string path)
        {
            var file = LoadAirportCsv(path);
            Dictionary<string, Airport> airportDictionary = new();
            // Skip the CSV header and index each parsed airport by its ICAO code.
            foreach (var line in file.Skip(1)) 
            {
                Airport airport = ParseAirport(line);
                airportDictionary[airport.Icao] = airport;
            }

            return airportDictionary;
        }
    }
}

