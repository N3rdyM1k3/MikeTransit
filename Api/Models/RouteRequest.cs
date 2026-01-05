using System;

namespace Api.Models
{
    public class RouteRequest
    {
        public required string FromAddress { get; set; }
        public required string ToAddress { get; set; }
        public required DateTime? ArriveBy { get; set; }
        public required RouteType RouteType { get; set; }
    }
}
