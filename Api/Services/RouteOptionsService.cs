
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using Api.Models;
using Microsoft.Extensions.Configuration;
using Api.Services.Google.Models;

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

        // Local enums for travel mode and vehicle type
        private enum TravelModeEnum { Unknown, Walk, Transit }
        private enum VehicleTypeEnum { Unknown, Bus, Rail, HeavyRail, Subway, Tram, MetroRail }

        private List<RouteOption> SummarizeRouteOptions(Api.Services.Google.Models.RoutesApiResponse? apiResponse)
        {
            /*
            * Quick commentary -- I haven't typically used private functions like this.
            * I would normally have private class level methods, probably below the main method. 
            * but I liked the tightness and readability. 
            */



            // Helper to parse travel mode
            TravelModeEnum ParseTravelMode(string? mode)
            {
                return mode?.ToUpperInvariant() switch
                {
                    "WALK" => TravelModeEnum.Walk,
                    "TRANSIT" => TravelModeEnum.Transit,
                    _ => TravelModeEnum.Unknown
                };
            }

            // Helper to parse vehicle type
            VehicleTypeEnum ParseVehicleType(string? type)
            {
                return type?.ToUpperInvariant() switch
                {
                    "BUS" => VehicleTypeEnum.Bus,
                    "RAIL" => VehicleTypeEnum.Rail,
                    "HEAVY_RAIL" => VehicleTypeEnum.HeavyRail,
                    "SUBWAY" => VehicleTypeEnum.Subway,
                    "TRAM" => VehicleTypeEnum.Tram,
                    "METRO_RAIL" => VehicleTypeEnum.MetroRail,
                    _ => VehicleTypeEnum.Unknown
                };
            }

            // Process each step in the route to accumulate durations
            void ProcessRouteStep(RoutesApiStep step, RouteOption routeOption)
            {

                // todo: could be cleaner? definitely should review the vehical type 
                int duration = int.Parse(step.StaticDuration.TrimEnd('s'));
                routeOption.TotalDurationSeconds += duration;
                var travelMode = ParseTravelMode(step.TravelMode);
                if (travelMode == TravelModeEnum.Walk)
                    routeOption.WalkDurationSeconds += duration;
                else if (travelMode == TravelModeEnum.Transit && step.TransitDetails != null)
                {
                    var vehicleType = ParseVehicleType(step.TransitDetails.TransitLine?.Vehicle?.Type);
                    if (vehicleType == VehicleTypeEnum.Bus)
                        routeOption.BusDurationSeconds += duration;
                    else if (vehicleType == VehicleTypeEnum.Rail || vehicleType == VehicleTypeEnum.HeavyRail || vehicleType == VehicleTypeEnum.Subway || vehicleType == VehicleTypeEnum.Tram || vehicleType == VehicleTypeEnum.MetroRail)
                        routeOption.TrainDurationSeconds += duration;
                }
            }

            var options = new List<RouteOption>();
            if (apiResponse?.Routes != null)
            {
                foreach (var route in apiResponse.Routes)
                {
                    var routeOption = new RouteOption();
                    foreach (var leg in route.Legs)
                    {
                        foreach (var step in leg.Steps)
                        {
                            ProcessRouteStep(step, routeOption);
                        }
                    }
                    options.Add(routeOption);
                }
            }
            return options;
        }
    }
}