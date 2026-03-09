// FlightRadarBaseService.cs - Abstract base class for flight radar services
// This class defines the contract for flight tracking operations and provides a base implementation.
// It implements the IFlightRadarService interface with abstract methods for flight tracking.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  abstract class FlightRadarBaseService : IFlightRadarService
  {
    // Interface implementation
    public abstract void TrackFlight(string flightNumber);
    public abstract FlightPosition GetFlightPosition(string flightNumber);
    public abstract List<Flight> GetAllTrackedFlights();
    public abstract void UpdateFlightPositions();
    public abstract void DisplayFlightMap();

    // Additional abstract methods
    public abstract bool IsFlightTracked(string flightNumber);
    public abstract void StopTrackingFlight(string flightNumber);
    public abstract List<FlightPosition> GetFlightHistory(string flightNumber);
    public abstract void SetTrackingInterval(int seconds);
    public abstract Dictionary<string, FlightPosition> GetAllFlightPositions();
  }
}