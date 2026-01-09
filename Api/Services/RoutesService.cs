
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
            var json = await GetGoogleRoutesJson(request, apiKey);
            // Deserialize to internal model and return as object
            var apiResponse = JsonConvert.DeserializeObject<Api.Services.Google.Models.RoutesApiResponse>(json);
            return new RouteResult { RawJson = apiResponse };
        }

        private async Task<string> GetGoogleRoutesJson(RouteRequest request, string apiKey)
        {
            var url = "https://routes.googleapis.com/directions/v2:computeRoutes";
            var body = new
            {
                origin = new { address = request.FromAddress },
                destination = new { address = request.ToAddress },
                travelMode = "TRANSIT",
                // Optionally add arrivalTime if provided
                arrivalTime = request.ArriveBy.HasValue ? request.ArriveBy.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ") : null
            };
            var jsonBody = JsonConvert.SerializeObject(body, new JsonSerializerSettings { NullValueHandling = NullValueHandling.Ignore });
            using var client = new HttpClient();
            var content = new StringContent(jsonBody, System.Text.Encoding.UTF8, "application/json");
            var requestMessage = new HttpRequestMessage(HttpMethod.Post, url)
            {
                Content = content
            };
            requestMessage.Headers.Add("X-Goog-Api-Key", apiKey);
            requestMessage.Headers.Add("X-Goog-FieldMask", "routes.legs.steps.travelMode,routes.legs.steps.transitDetails");
            var response = await client.SendAsync(requestMessage);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
