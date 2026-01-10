
using Microsoft.AspNetCore.Mvc;
using Api.Models;
using Api.Services;

namespace Api.Controllers
{
    [ApiController]
    [Route("routes")]
    public class RoutesController : ControllerBase
    {
        private readonly IRouteOptionsService _routesService;

        public RoutesController(IRouteOptionsService routesService)
        {
            _routesService = routesService;
        }

        [HttpGet("transit")]
        public async Task<IActionResult> GetTransitRoute([
            FromQuery] string fromAddress,
            [FromQuery] string toAddress,
            [FromQuery] DateTime? arriveBy,
            [FromQuery] RouteType routeType = RouteType.Transit)
        {
            if (string.IsNullOrWhiteSpace(fromAddress) || string.IsNullOrWhiteSpace(toAddress))
            {
                return BadRequest("Both fromAddress and toAddress are required.");
            }

            var request = new RouteRequest
            {
                FromAddress = fromAddress,
                ToAddress = toAddress,
                ArriveBy = arriveBy,
                RouteType = routeType
            };

            var result = await _routesService.GetRouteOptionsAsync(request);
            return Ok(result);
        }
    }
}
