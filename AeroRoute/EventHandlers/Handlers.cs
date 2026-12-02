using System;

namespace AeroRoute.EventHandlers
{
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
