
using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Collections.Generic;
using Newtonsoft.Json;
using Api.Models;
using Microsoft.Extensions.Configuration;

namespace Api.Services
{
    public class RoutesService : IRoutesService
    {
        private readonly IConfiguration _configuration;

        public RoutesService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<RouteResult> GetRoutesAsync(RouteRequest request)
        {
            var apiKey = _configuration["GoogleApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("GoogleApiKey is missing from configuration.");
            }
            var json = await GetGoogleDirectionsJson(request, apiKey);
            var result = JsonConvert.DeserializeObject<RouteResult>(json);
            return result ?? new RouteResult();
        }

        private async Task<string> GetGoogleDirectionsJson(RouteRequest request, string apiKey)
        {
            var url = $"https://maps.googleapis.com/maps/api/directions/json?origin={Uri.EscapeDataString(request.FromAddress)}&destination={Uri.EscapeDataString(request.ToAddress)}&mode=transit&key={apiKey}";
            if (request.ArriveBy.HasValue)
            {
                var unixTime = ((DateTimeOffset)request.ArriveBy.Value).ToUnixTimeSeconds();
                url += $"&arrival_time={unixTime}";
            }
            using var client = new HttpClient();
            var response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
