using System;

namespace AeroRoute.EventHandlers
{
    // Event callbacks keep status messages separate from calculation and export logic.
    public class Handlers
    {
        public void OnRouteExported(object? sender, EventArgs e)
        {
            Console.WriteLine("Route exported successfully!");
        }

        public void OnRouteCalculated(object? sender, EventArgs e)
        {
            Console.WriteLine("Route calculated successfully!");
        }
    }
}
