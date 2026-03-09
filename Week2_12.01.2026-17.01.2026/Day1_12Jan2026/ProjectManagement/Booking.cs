// Booking.cs - Model class representing a flight booking
// This class holds booking details including booking ID, flight ID, passenger information,
// number of seats, and booking status.
using System;

namespace AirlineCaseStudy
{
  class Booking
  {
    private string bookingId;
    private int flightId;
    private string passengerName;
    private int seats;
    private DateTime bookingDate;
    private BookingStatus status;

    public string BookingId
    {
      get { return bookingId; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Booking ID cannot be empty.");
        bookingId = value;
      }
    }

    public int FlightId
    {
      get { return flightId; }
      set
      {
        if (value <= 0)
          throw new ArgumentException("Flight ID must be positive.");
        flightId = value;
      }
    }

    public string PassengerName
    {
      get { return passengerName; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Passenger name cannot be empty.");
        passengerName = value;
      }
    }

    public int Seats
    {
      get { return seats; }
      set
      {
        if (value <= 0)
          throw new ArgumentException("Seats must be positive.");
        seats = value;
      }
    }

    public DateTime BookingDate
    {
      get { return bookingDate; }
      set { bookingDate = value; }
    }

    public BookingStatus Status
    {
      get { return status; }
      set { status = value; }
    }

    public Booking(string bookingId, int flightId, string passengerName, int seats)
    {
      this.bookingId = bookingId;
      this.flightId = flightId;
      this.passengerName = passengerName;
      this.seats = seats;
      this.bookingDate = DateTime.Now;
      this.status = BookingStatus.Confirmed;
    }

    public override string ToString()
    {
      return $"Booking ID: {BookingId} | Flight: {FlightId} | Passenger: {PassengerName} | Seats: {Seats} | Date: {BookingDate:yyyy-MM-dd HH:mm} | Status: {Status}";
    }
  }

  enum BookingStatus
  {
    Confirmed,
    Cancelled,
    Pending
  }
}