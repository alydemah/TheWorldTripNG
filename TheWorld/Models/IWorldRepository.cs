using System.Collections.Generic;

namespace TheWorld.Models
{
    public interface IWorldRepository
    {
        IEnumerable<Trip> GetAllTrips();
        IEnumerable<Trip> GetAllTripsWithStops();
        Trip GetTripByName(string tripName);
        Trip GetTripById(int id);

        void AddTrip(Trip trip);
        void AddStop(string tripName, Stop newStop);

        bool SaveAll();
    }
}
