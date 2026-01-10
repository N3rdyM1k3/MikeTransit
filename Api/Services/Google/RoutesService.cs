using System;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Api.Models;
using Microsoft.Extensions.Configuration;
using Api.Services.Google.Models;

namespace Api.Services.Google
{
    public class RoutesService
    {
        private readonly IConfiguration _configuration;
        public RoutesService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<RoutesApiResponse?> GetGoogleRoutesAsync(RouteRequest request)
        {
            var apiKey = _configuration["GoogleApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                throw new InvalidOperationException("GoogleApiKey is missing from configuration.");
            }
            var url = "https://routes.googleapis.com/directions/v2:computeRoutes";
            var body = new
            {
                origin = new { address = request.FromAddress },
                destination = new { address = request.ToAddress },
                travelMode = "TRANSIT",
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
            requestMessage.Headers.Add("X-Goog-FieldMask", "routes.legs.steps.travelMode,routes.legs.steps.transitDetails,routes.legs.steps.staticDuration");
            var response = await client.SendAsync(requestMessage);
            response.EnsureSuccessStatusCode();
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<RoutesApiResponse>(json);
        }
    }
}
