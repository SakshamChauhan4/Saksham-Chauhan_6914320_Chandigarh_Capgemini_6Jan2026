// BookingService.cs - Implementation of booking service
// This class handles flight booking operations including creating, viewing, and canceling bookings.
// It depends on the airline service for flight information and inherits from BookingBaseService.
// Temporary file handling: Bookings are saved to/loaded from 'bookings_temp.json'
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace AirlineCaseStudy
{
  class BookingService : BookingBaseService
  {
    private List<Booking> bookings;
    private IAirlineService airlineService;

    public BookingService(IAirlineService airlineService)
    {
      this.airlineService = airlineService;
      LoadBookings();
    }

    private void LoadBookings()
    {
      string filePath = "bookings_temp.json";
      if (File.Exists(filePath))
      {
        string json = File.ReadAllText(filePath);
        bookings = JsonSerializer.Deserialize<List<Booking>>(json) ?? new List<Booking>();
      }
      else
      {
        bookings = new List<Booking>();
      }
    }

    private void SaveBookings()
    {
      string filePath = "bookings_temp.json";
      string json = JsonSerializer.Serialize(bookings, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(filePath, json);
    }

    public override void CreateBooking(int flightId, string passengerName, int seats)
    {
      var flight = airlineService.GetFlightById(flightId);
      if (flight == null)
        throw new ArgumentException("Flight not found.");

      if (!airlineService.BookFlight(flightId, seats))
        throw new InvalidOperationException("Unable to book seats.");

      string bookingId = $"BK{DateTime.Now:yyyyMMddHHmmss}{bookings.Count + 1}";
      var booking = new Booking(bookingId, flightId, passengerName, seats);
      bookings.Add(booking);
      SaveBookings();

      Console.WriteLine($"Booking created successfully. Booking ID: {bookingId}");
    }

    public override void CancelBooking(string bookingId)
    {
      var booking = GetBooking(bookingId);
      if (booking == null)
        throw new ArgumentException("Booking not found.");

      booking.Status = BookingStatus.Cancelled;
      // Return seats to flight
      var flight = airlineService.GetFlightById(booking.FlightId);
      if (flight != null)
        flight.AvailableSeats += booking.Seats;
      airlineService.Save();
      SaveBookings();

      Console.WriteLine($"Booking {bookingId} cancelled successfully.");
    }

    public override Booking? GetBooking(string bookingId)
    {
      return bookings.FirstOrDefault(b => b.BookingId == bookingId);
    }

    public override List<Booking> GetBookingsByPassenger(string passengerName)
    {
      return bookings.Where(b => b.PassengerName.Equals(passengerName, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public override void DisplayBookings()
    {
      Console.WriteLine("All Bookings:");
      Console.WriteLine("=============");

      foreach (var booking in bookings)
      {
        Console.WriteLine(booking.ToString());
        Console.WriteLine("-----------------------------");
      }
    }

    public override bool ValidateBooking(string bookingId)
    {
      var booking = GetBooking(bookingId);
      return booking != null && booking.Status == BookingStatus.Confirmed;
    }

    public override decimal CalculateTotalAmount(string bookingId)
    {
      var booking = GetBooking(bookingId);
      if (booking == null) return 0;

      var flight = airlineService.GetFlightById(booking.FlightId);
      return flight?.Price * booking.Seats ?? 0;
    }

    public override void UpdateBookingStatus(string bookingId, BookingStatus status)
    {
      var booking = GetBooking(bookingId);
      if (booking != null)
        booking.Status = status;
    }

    public override List<Booking> GetBookingsByDateRange(DateTime startDate, DateTime endDate)
    {
      return bookings.Where(b => b.BookingDate >= startDate && b.BookingDate <= endDate).ToList();
    }

    public override void SendBookingConfirmation(string bookingId)
    {
      var booking = GetBooking(bookingId);
      if (booking != null)
        Console.WriteLine($"Booking confirmation sent for {bookingId} to {booking.PassengerName}");
    }
  }
}