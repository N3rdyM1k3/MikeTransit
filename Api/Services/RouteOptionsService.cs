
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using Api.Models;
using Microsoft.Extensions.Configuration;

namespace Api.Services
{
    public class RouteOptionsService : IRouteOptionsService
        {
            private readonly IConfiguration _configuration;

            public RouteOptionsService(IConfiguration configuration)
            {
                _configuration = configuration;
            }

        public async Task<List<RouteOption>> GetRouteOptionsAsync(RouteRequest request)
        {
            var googleRoutesService = new Api.Services.Google.RoutesService(_configuration);
            var apiResponse = await googleRoutesService.GetGoogleRoutesAsync(request);
            return SummarizeRouteOptions(apiResponse);
        }

        private List<RouteOption> SummarizeRouteOptions(Api.Services.Google.Models.RoutesApiResponse? apiResponse)
        {
            var options = new List<RouteOption>();
            if (apiResponse?.Routes != null)
            {
                foreach (var route in apiResponse.Routes)
                {
                    int total = 0, walk = 0, bus = 0, train = 0;
                    foreach (var leg in route.Legs)
                    {
                        foreach (var step in leg.Steps)
                        {
                            int duration = ParseDurationSeconds(step.Duration);
                            total += duration;
                            if (step.TravelMode == "WALK")
                                walk += duration;
                            else if (step.TravelMode == "TRANSIT" && step.TransitDetails != null)
                            {
                                var vehicleType = step.TransitDetails.TransitLine?.Vehicle?.Type?.ToUpperInvariant();
                                if (vehicleType == "BUS")
                                    bus += duration;
                                else if (vehicleType == "RAIL" || vehicleType == "HEAVY_RAIL" || vehicleType == "SUBWAY" || vehicleType == "TRAM" || vehicleType == "METRO_RAIL")
                                    train += duration;
                            }
                        }
                    }
                    options.Add(new RouteOption
                    {
                        TotalDurationSeconds = total,
                        WalkDurationSeconds = walk,
                        BusDurationSeconds = bus,
                        TrainDurationSeconds = train
                    });
                }
            }
            return options;
        }

        private int ParseDurationSeconds(string duration)
        {
            // Google returns ISO 8601 duration, e.g., "360s" or "PT6M"
            if (string.IsNullOrWhiteSpace(duration)) return 0;
            if (duration.EndsWith("s") && int.TryParse(duration.TrimEnd('s'), out int sec))
                return sec;
            if (duration.StartsWith("PT"))
            {
                // Parse ISO 8601 duration (PT#H#M#S)
                int total = 0;
                var d = duration.Substring(2);
                int idx;
                if ((idx = d.IndexOf('H')) >= 0)
                {
                    if (int.TryParse(d.Substring(0, idx), out int h)) total += h * 3600;
                    d = d.Substring(idx + 1);
                }
                if ((idx = d.IndexOf('M')) >= 0)
                {
                    if (int.TryParse(d.Substring(0, idx), out int m)) total += m * 60;
                    d = d.Substring(idx + 1);
                }
                if ((idx = d.IndexOf('S')) >= 0)
                {
                    if (int.TryParse(d.Substring(0, idx), out int s)) total += s;
                }
                return total;
            }
            return 0;
    }

    }
}
