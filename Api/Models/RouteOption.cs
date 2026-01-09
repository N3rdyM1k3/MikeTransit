using System;

namespace Api.Models
{
    public class RouteOption
    {
        public int TotalDurationSeconds { get; set; }
        public int WalkDurationSeconds { get; set; }
        public int BusDurationSeconds { get; set; }
        public int TrainDurationSeconds { get; set; }
        // Add more modes as needed (Car, Bike, etc.)
    }
}
