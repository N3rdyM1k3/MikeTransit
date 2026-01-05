using System.Collections.Generic;

namespace Api.Models
{
    public class RouteOption
    {
        public string Summary { get; set; } = string.Empty;
        public List<Leg> Legs { get; set; } = new();
    }
}
