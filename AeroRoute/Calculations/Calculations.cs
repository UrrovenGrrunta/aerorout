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
            const double pi = Math.PI;
            double radDepLat = depLat * (pi / 180.0);
            double radDepLon = depLon * (pi /180.0);
            double radArrLat = arrLat * (pi /180.0);
            double radArrLon = arrLon * (pi /180.0);
            double deltaLat = radArrLat - raddepLat;
            double delttoLon = arrLon - arrLat;
            
            double distance = 0.0;

            const double R = 3440.07;

            return distance;
        }  
    }  
}