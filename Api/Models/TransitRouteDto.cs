namespace Api.Models
{
    public class TransitRouteDto
    {
        public string? TravelMode { get; set; } // e.g., "TRANSIT"
        public string? LineShortName { get; set; } // e.g., "Red Line"
        public string? VehicleType { get; set; } // e.g., "SUBWAY"
        public string? DepartureStop { get; set; } // e.g., "Peachtree Center"
        public string? ArrivalStop { get; set; } // e.g., "Midtown"
        public string? DepartureTime { get; set; } // e.g., "8:15am"
        public string? ArrivalTime { get; set; } // e.g., "8:25am"
        public int? NumStops { get; set; } // e.g., 3
        public string? Headsign { get; set; } // e.g., "North Springs"
    }
}
