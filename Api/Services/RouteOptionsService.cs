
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
            throw new NotImplementedException();
        }

    }
}
