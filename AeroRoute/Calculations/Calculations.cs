using System;

namespace AeroRoute.Calculations
{
    public class Calculations
    {
        // Calculate the great-circle distance between two airports in nautical miles.
        public double CalculateHarversineDistance(double depLat, double depLon, double arrLat, double arrLon)
        {
            if (!double.IsFinite(depLat) 
            || !double.IsFinite(depLon) 
            || !double.IsFinite(arrLat) 
            || !double.IsFinite(arrLon))
            {
                
                throw new ArgumentException("Coordinates must be finite numbers");
            }


            if (!(-90.0 <= depLat) || !(90 >= depLat) || !(-90.0 <= arrLat) || !(90.0 >= arrLat))
            {
                throw new ArgumentException("Lattitude must be between -90 and 90.");
            }
            if (!(-180.0 <= depLon) || !(180.0 >= depLon) || !(-180.0 <= arrLon) || !(180.0 >= arrLon))
            {
                throw new ArgumentException("Longitude must be between -180 and 180");
            }
            // Haversine uses radians, while airport coordinates are stored in degrees.
            const double pi = Math.PI;
            double radDepLat = depLat * (pi / 180.0);
            double radDepLon = depLon * (pi /180.0);
            double radArrLat = arrLat * (pi /180.0);
            double radArrLon = arrLon * (pi /180.0);
            
            double deltaLat = radArrLat - radDepLat;
            double deltaLon = radArrLon - radDepLon;
            
            const double R = 3440.07; // Where R - the approximate average radius of the Earth

            // Combine latitude and longitude differences to calculate the haversine term.
            double part_one = Math.Pow(Math.Sin(deltaLat / 2), 2);
            double part_two = Math.Cos(radDepLat) * Math.Cos(radArrLat) * Math.Pow(Math.Sin(deltaLon / 2), 2);
            double a = part_two + part_one;
            // Floating-point rounding can push a slightly outside [0, 1], making sqrt(1 - a) invalid.
            if (a < 0.0)
            {
                a = 0.0;
            }

            if (a > 1.0)
            {
                a = 1.0;
            }

            // Convert the haversine term to a central angle, then scale it by Earth's radius in nautical miles.
            double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a)); // Where C is central angle

            double distance = c * R;
            
            return distance;
        }

        // Return estimated flight duration in decimal hours (NM divided by KT).
        public double CalculateFlightTime(double distanceNm, double groundSpeed)
        {
            if (!double.IsFinite(distanceNm)
                || !double.IsFinite(groundSpeed))
            {
                throw new ArgumentException("Distance and ground speed must be finite numbers");
            }

            if (distanceNm < 0.0)
            {
                throw new ArgumentException("Distance cannot be negative.");
            }

            if (groundSpeed <= 0.0)
            {
                throw new ArgumentException("Ground speed must be greater than zero.");
            }
            double time = distanceNm / groundSpeed;
            return time;
        }
    }  
}