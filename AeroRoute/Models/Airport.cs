namespace AeroRoute.Models
{
    // Immutable airport data used by lookup and route calculations.
    public record Airport(
        string Icao,
        string Name,
        double Latitude,
        double Longitude
        );
}
