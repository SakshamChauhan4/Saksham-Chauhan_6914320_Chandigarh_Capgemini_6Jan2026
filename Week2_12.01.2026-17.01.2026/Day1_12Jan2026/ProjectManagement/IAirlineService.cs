// IAirlineService.cs - Interface for airline service operations
// This interface defines the contract for managing flight-related operations,
// including displaying, retrieving, and searching flights.
// Temporary: Added Save method for file persistence.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  interface IAirlineService
  {
    void DisplayFlights();
    List<Flight> GetAllFlights();
    Flight GetFlightById(int flightId);
    List<Flight> SearchFlights(string source, string destination);
    bool BookFlight(int flightId, int seats);
    void AddFlight(Flight flight);
    void RemoveFlight(int flightId);
    void Save();
  }
}
