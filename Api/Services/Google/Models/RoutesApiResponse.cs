using System.Collections.Generic;
using Newtonsoft.Json;

namespace Api.Services.Google.Models
{
    public class RoutesApiResponse
    {
        [JsonProperty("routes")]
        public List<RoutesApiRoute> Routes { get; set; } = new();
    }

    public class RoutesApiRoute
    {
        [JsonProperty("legs")]
        public List<RoutesApiLeg> Legs { get; set; } = new();
    }

    public class RoutesApiLeg
    {
        [JsonProperty("steps")]
        public List<RoutesApiStep> Steps { get; set; } = new();
        [JsonProperty("distanceMeters")]
        public int DistanceMeters { get; set; }
        [JsonProperty("staticDuration")]
        public string StaticDuration { get; set; } = string.Empty;
        [JsonProperty("startLocation")]
        public RoutesApiLocation? StartLocation { get; set; }
        [JsonProperty("endLocation")]
        public RoutesApiLocation? EndLocation { get; set; }
    }

    public class RoutesApiStep
    {
        [JsonProperty("travelMode")]
        public string TravelMode { get; set; } = string.Empty;
        [JsonProperty("transitDetails")]
        public RoutesApiTransitDetails? TransitDetails { get; set; }
        [JsonProperty("distanceMeters")]
        public int DistanceMeters { get; set; }
        [JsonProperty("StaticDuration")]
        public string StaticDuration { get; set; } = string.Empty;
        [JsonProperty("startLocation")]
        public RoutesApiLocation? StartLocation { get; set; }
        [JsonProperty("endLocation")]
        public RoutesApiLocation? EndLocation { get; set; }
    }

    public class RoutesApiTransitDetails
    {
        [JsonProperty("headsign")]
        public string Headsign { get; set; } = string.Empty;
        [JsonProperty("stopCount")]
        public int StopCount { get; set; }
        [JsonProperty("transitLine")]
        public RoutesApiTransitLine? TransitLine { get; set; }
        [JsonProperty("departureStop")]
        public RoutesApiTransitStop? DepartureStop { get; set; }
        [JsonProperty("arrivalStop")]
        public RoutesApiTransitStop? ArrivalStop { get; set; }
        [JsonProperty("departureTime")]
        public RoutesApiTime? DepartureTime { get; set; }
        [JsonProperty("arrivalTime")]
        public RoutesApiTime? ArrivalTime { get; set; }
    }

    public class RoutesApiTransitLine
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("shortName")]
        public string ShortName { get; set; } = string.Empty;
        [JsonProperty("color")]
        public string Color { get; set; } = string.Empty;
        [JsonProperty("vehicle")]
        public RoutesApiVehicle? Vehicle { get; set; }
    }

    public class RoutesApiVehicle
    {
        [JsonProperty("type")]
        public string Type { get; set; } = string.Empty;
    }

    public class RoutesApiTransitStop
    {
        [JsonProperty("name")]
        public string Name { get; set; } = string.Empty;
        [JsonProperty("location")]
        public RoutesApiLocation? Location { get; set; }
    }

    public class RoutesApiLocation
    {
        [JsonProperty("latLng")]
        public RoutesApiLatLng? LatLng { get; set; }
    }

    public class RoutesApiLatLng
    {
        [JsonProperty("latitude")]
        public double Latitude { get; set; }
        [JsonProperty("longitude")]
        public double Longitude { get; set; }
    }

    public class RoutesApiTime
    {
        [JsonProperty("text")]
        public string Text { get; set; } = string.Empty;
        [JsonProperty("timeZone")]
        public string TimeZone { get; set; } = string.Empty;
        [JsonProperty("value")]
        public string Value { get; set; } = string.Empty;
    }
}
