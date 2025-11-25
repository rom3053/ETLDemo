using ETL.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ETLDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaxiTripsController : ControllerBase
    {
        private readonly ITaxiTripService _taxiTripService;

        public TaxiTripsController(ITaxiTripService taxiTripService)
        {
            _taxiTripService = taxiTripService;
        }

        [HttpGet("highest-average-tip-pulocaton")]
        public async Task<IActionResult> GetHighestAverageTipPULocation()
        {
            var result = await _taxiTripService.GetHighestAverageTipPULocation();

            return Ok(result);
        }

        [HttpGet("top-100-distance")]
        public async Task<IActionResult> Get100TopFaresByTripDistance([FromQuery] int? puLocationId = null)
        {
            var result = await _taxiTripService.Get100TopFaresByTripDistance(puLocationId);

            return Ok(result);
        }

        [HttpGet("top-100-longest-time")]
        public async Task<IActionResult> GetHighestAverageTipPULocation([FromQuery] int? puLocationId = null)
        {
            var result = await _taxiTripService.Get100TopFaresByLongestTimeTrip(puLocationId);

            return Ok(result);
        }
    }
}
