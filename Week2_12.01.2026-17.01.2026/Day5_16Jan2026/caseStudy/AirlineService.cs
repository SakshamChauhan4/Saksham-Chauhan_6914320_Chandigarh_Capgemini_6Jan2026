using System;

namespace AirlineCaseStudy
{
  // Sealed class
  public sealed class AirlineService : AbstractAirlineService, IPassengerServices
  {
    // public field like beginner
    public string serviceVersion = "1.0";

    // Implementing abstract method
    public override void bookFlight(string flightId, string passengerName)
    {
      Console.WriteLine("Booking flight " + flightId + " for passenger " + passengerName);
      // Implementation logic here
    }

    // Overriding virtual method
    public override void cancelFlight(string bookingId)
    {
      base.cancelFlight(bookingId);
      Console.WriteLine("Additional cancellation logic in sealed class.");
    }

    // Implementing IPassengerServices methods
    public void checkIn(string bookingId)
    {
      Console.WriteLine("Checking in for booking ID: " + bookingId);
    }

    public void getBoardingPass(string bookingId)
    {
      Console.WriteLine("Generating boarding pass for booking ID: " + bookingId);
    }

    public void updatePassengerInfo(string passengerId, string newInfo)
    {
      Console.WriteLine("Updating info for passenger " + passengerId + ": " + newInfo);
    }

    public void getPassengerHistory(string passengerId)
    {
      Console.WriteLine("Retrieving history for passenger " + passengerId);
    }

    public void requestRefund(string bookingId)
    {
      Console.WriteLine("Processing refund for booking ID: " + bookingId);
    }
  }
}