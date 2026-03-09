// IFlightRadarService.cs - Interface for flight radar service operations
// This interface defines the contract for flight tracking and radar operations,
// including tracking flights, getting positions, and updating flight data.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  interface IFlightRadarService
  {
    void TrackFlight(string flightNumber);
    FlightPosition GetFlightPosition(string flightNumber);
    List<Flight> GetAllTrackedFlights();
    void UpdateFlightPositions();
    void DisplayFlightMap();
    void StopTrackingFlight(string flightNumber);
  }
}