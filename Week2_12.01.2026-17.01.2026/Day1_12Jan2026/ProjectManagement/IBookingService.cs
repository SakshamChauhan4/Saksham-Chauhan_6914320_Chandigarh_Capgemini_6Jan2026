// IBookingService.cs - Interface for booking service operations
// This interface defines the contract for managing flight booking operations,
// including creating, canceling, and retrieving bookings.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  interface IBookingService
  {
    void CreateBooking(int flightId, string passengerName, int seats);
    void CancelBooking(string bookingId);
    Booking? GetBooking(string bookingId);
    List<Booking> GetBookingsByPassenger(string passengerName);
    void DisplayBookings();
    bool ValidateBooking(string bookingId);
    decimal CalculateTotalAmount(string bookingId);
  }
}