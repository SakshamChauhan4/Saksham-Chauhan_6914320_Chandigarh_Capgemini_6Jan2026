// BookingBaseService.cs - Abstract base class for booking services
// This class defines the contract for booking operations and provides a base implementation.
// It implements the IBookingService interface with abstract methods for booking management.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  abstract class BookingBaseService : IBookingService
  {
    // Interface implementation
    public abstract void CreateBooking(int flightId, string passengerName, int seats);
    public abstract void CancelBooking(string bookingId);
    public abstract Booking GetBooking(string bookingId);
    public abstract List<Booking> GetBookingsByPassenger(string passengerName);
    public abstract void DisplayBookings();

    // Additional abstract methods
    public abstract bool ValidateBooking(string bookingId);
    public abstract decimal CalculateTotalAmount(string bookingId);
    public abstract void UpdateBookingStatus(string bookingId, BookingStatus status);
    public abstract List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate);
    public abstract void SendBookingConfirmation(string bookingId);
  }
}