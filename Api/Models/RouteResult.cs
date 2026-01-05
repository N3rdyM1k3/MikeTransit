namespace Api.Models
{
    // ...existing code...
    using System.Collections.Generic;
    public class RouteResult
    {
    public List<RouteOption> Routes { get; set; } = new();
        public string Status { get; set; } = string.Empty;
    }
}
