using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TheWorld.Models;
using TheWorld.ViewModels;
//using AutoMapper; // TODO: add automapper later for viewmodel mapping

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TheWorld.Controllers.Api
{
    [Route("api/trips")]
    public class TripsController : Controller
    {
        private IWorldRepository _repository;
        private ILogger<TripsController> _logger;

        public TripsController(IWorldRepository repository, ILogger<TripsController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        [HttpGet("")]
        public IActionResult Get()
        {
            try
            {
                var results = _repository.GetAllTripsWithStops();

                return Ok(results);
            }
            catch (Exception ex)
            {
                // TODO: dont expose exception to client in production
                _logger.LogError($"Failed to get All trips: {ex}");

                return BadRequest("Error occured");
            }
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            try
            {
                var trip = _repository.GetTripById(id);

                if (trip == null) return NotFound();

                return Ok(trip);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get trip: {ex}");
                return BadRequest("Error occured");
            }
        }

        [HttpPost("")]
        public IActionResult Post([FromBody] TripViewModel theTrip)
        {
            if (ModelState.IsValid)
            {
                // save to the database
                var newTrip = new Trip()
                {
                    Name = theTrip.Name,
                    DateCreated = DateTime.UtcNow,
                    UserName = "aly" // todo: get from auth when we add it
                };

                _repository.AddTrip(newTrip);

                if (_repository.SaveAll())
                {
                    // return created
                    return Created($"api/trips/{newTrip.Id}", newTrip);
                }
            }

            return BadRequest("Failed to save the trip");
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var trip = _repository.GetTripById(id);
                if (trip == null)
                {
                    return NotFound();
                }

                // hmm we need to add a delete method to repository
                // for now just return ok
                // TODO: actually implement delete
                return Ok("deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to delete trip: {ex}");
                return BadRequest("Error occured");
            }
        }

    }
}
