using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TheWorld.Models
{
    public class WorldContextSeedData
    {
        private WorldContext _context;

        public WorldContextSeedData(WorldContext context)
        {
            _context = context;
        }

        public async Task EnsureSeedData()
        {
            if (!_context.Trips.Any())
            {
                // add seed data
                var usTrip = new Trip()
                {
                    DateCreated = DateTime.UtcNow,
                    Name = "US Trip",
                    UserName = "aly",
                    Stops = new List<Stop>()
                    {
                        new Stop() {  Name = "Atlanta, GA", Arrival = new DateTime(2020, 6, 4), Latitude = 33.748995, Longitude = -84.387982, Order = 0 },
                        new Stop() {  Name = "New York, NY", Arrival = new DateTime(2020, 6, 9), Latitude = 40.712784, Longitude = -74.005941, Order = 1 },
                        new Stop() {  Name = "Los Angles, CA", Arrival = new DateTime(2020, 6, 14), Latitude = 34.052234, Longitude = -118.243685, Order = 2 },
                        new Stop() {  Name = "Seattle, WA", Arrival = new DateTime(2020, 6, 19), Latitude = 47.606209, Longitude = -122.332071, Order = 3 },
                    }
                };

                _context.Trips.Add(usTrip);
                _context.Stops.AddRange(usTrip.Stops);

                var europeTrip = new Trip()
                {
                    DateCreated = DateTime.UtcNow,
                    Name = "Europe Trip",
                    UserName = "aly",
                    Stops = new List<Stop>()
                    {
                        new Stop() { Name = "London, England", Arrival = new DateTime(2020, 8, 1), Latitude = 51.507351, Longitude = -0.127758, Order = 0 },
                        new Stop() { Name = "Paris, France", Arrival = new DateTime(2020, 8, 5), Latitude = 48.856614, Longitude = 2.352222, Order = 1 },
                        new Stop() { Name = "Rome, Italy", Arrival = new DateTime(2020, 8, 10), Latitude = 41.902783, Longitude = 12.496366, Order = 2 },
                    }
                };

                _context.Trips.Add(europeTrip);
                _context.Stops.AddRange(europeTrip.Stops);

                await _context.SaveChangesAsync();
            }
        }

    }
}
