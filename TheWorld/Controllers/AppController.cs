using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TheWorld.Models;

namespace TheWorld.Controllers
{
    public class AppController : Controller
    {
        private IWorldRepository _repository;
        private ILogger<AppController> _logger;

        public AppController(IWorldRepository repository, ILogger<AppController> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public IActionResult Index()
        {
            // get the trips for the user to display
            var data = _repository.GetAllTrips();

            return View(data);
        }

        public IActionResult Trips()
        {
            try
            {
                var trips = _repository.GetAllTripsWithStops();

                return View(trips);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to get trips: {ex}");
                return Redirect("/error");
            }
        }

    }
}
