using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TheWorld.Models;
using TheWorld.ViewModels;

namespace TheWorld.Controllers.Api
{
    [Route("api/trips/{tripName}/stops")]
    public class StopsController : Controller
    {
        private IWorldRepository _repository;
        private ILogger<StopsController> _logger;

        public StopsController(IWorldRepository repository, ILogger<StopsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet("")]
        public IActionResult Get(string tripName)
        {
            try
            {
                var trip = _repository.GetTripByName(tripName);

                if (trip == null)
                {
                    return NotFound("Trip not found");
                }

                return Ok(trip.Stops.OrderBy(s => s.Order));
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to get stops: {0}", ex);
            }

            return BadRequest("Failed to get stops");
        }

        [HttpPost("")]
        public IActionResult Post(string tripName, [FromBody] StopViewModel vm)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var newStop = new Stop()
                    {
                        Name = vm.Name,
                        Latitude = vm.Latitude,
                        Longitude = vm.Longitude,
                        Arrival = vm.Arrival,
                        Order = vm.Order,
                    };

                    // lookup the geocodes
                    // TODO: add geocoding service later

                    _repository.AddStop(tripName, newStop);

                    if (_repository.SaveAll())
                    {
                        return Created($"api/trips/{tripName}/stops/{newStop.Name}", newStop);
                    }

                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to save new stop: {0}", ex);
            }

            return BadRequest("Failed to save new stop");
        }

    }
}
