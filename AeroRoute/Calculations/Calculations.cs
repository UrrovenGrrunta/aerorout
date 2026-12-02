using System;

namespace AeroRoute.Calculations
{
    public class Calculations
    {
        public double CalculateHarversineDistance(double depLat, double depLon, double arrLat, double arrLon)
        {
            if (!double.IsFinite(depLat) 
            || !double.IsFinite(depLon) 
            || !double.IsFinite(arrLat) 
            || !double.IsFinite(arrLon))
            {
                
                throw new ArgumentException("Coordinates must be finite numbers");
            }


            if (!(-90.0 <= depLat) || !(90 >= depLat) || !(-90.0 <= arrLat) || (90.0 >=arrLat))
            {
                throw new ArgumentException("Lattitude must be between -90 and 90.");
            }
            if (!(-180.0 <= depLon) || !(180.0 >= depLon) || (-180.0 <= arrLon) || !(180.0 >= arrLon))
            {
                throw new ArgumentException("Longitude must be between -180 and 180");
            }
            
            double radDepLat = depLat;
            double radDepLon = 0.0;
            double radArrLat = 0.0;
            double radArrLon = 0.0;
            double deltaLat = arrLat - depLat;
            double delttoLon = arrLon - arrLat;
            
            double distance = 0.0;

            const double R = 3440.07;

            return distance;
        }  
    }  
}