namespace Api.Models
{
    public class TransitDetails
    {
        public string LineName { get; set; } = string.Empty;
        public string LineShortName { get; set; } = string.Empty;
        public string LineColor { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public string DepartureStop { get; set; } = string.Empty;
        public string ArrivalStop { get; set; } = string.Empty;
        public string DepartureTime { get; set; } = string.Empty;
        public string ArrivalTime { get; set; } = string.Empty;
        public int NumStops { get; set; }
        public string Headsign { get; set; } = string.Empty;
    }
}
