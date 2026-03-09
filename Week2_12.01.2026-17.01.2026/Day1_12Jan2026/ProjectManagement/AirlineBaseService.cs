// AirlineBaseService.cs - Abstract base class for airline services
// This class defines the contract for airline operations and provides a base implementation.
// It implements the IAirlineService interface with abstract methods for flight management.
// Temporary: Added Save method for file persistence.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  abstract class AirlineBaseService : IAirlineService
  {
    public abstract void DisplayFlights();
    public abstract List<Flight> GetAllFlights();
    public abstract Flight GetFlightById(int flightId);
    public abstract List<Flight> SearchFlights(string source, string destination);
    public abstract bool BookFlight(int flightId, int seats);
    public abstract void AddFlight(Flight flight);
    public abstract void RemoveFlight(int flightId);
    public abstract void Save();
  }
}
