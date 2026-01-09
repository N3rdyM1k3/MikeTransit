using System;
using System.Threading.Tasks;
using Api.Models;

namespace Api.Services
{
    public interface IRouteOptionsService
    {
        Task<List<RouteOption>> GetRouteOptionsAsync(RouteRequest request);
    }
}
