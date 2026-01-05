using System;
using System.Threading.Tasks;
using Api.Models;

namespace Api.Services
{
    public interface IRoutesService
    {
        Task<RouteResult> GetRoutesAsync(RouteRequest request);
    }
}
