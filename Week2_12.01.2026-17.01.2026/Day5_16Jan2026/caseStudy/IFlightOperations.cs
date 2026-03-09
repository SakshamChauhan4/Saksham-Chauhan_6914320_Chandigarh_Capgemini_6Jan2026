using System;

namespace AirlineCaseStudy
{
  // Interface 1: IFlightOperations with at least 5 abstract methods
  public interface IFlightOperations
  {
    void bookFlight(string flightId, string passengerName);
    void cancelFlight(string bookingId);
    void updateFlight(string flightId, string newDetails);
    void getFlightDetails(string flightId);
    void searchFlights(string source, string destination);
  }
}