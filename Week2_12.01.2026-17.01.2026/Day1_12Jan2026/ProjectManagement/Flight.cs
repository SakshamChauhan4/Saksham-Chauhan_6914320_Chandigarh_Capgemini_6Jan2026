// Flight.cs - Model class representing a flight
// This class encapsulates flight information including ID, airline, source, destination,
// departure and arrival times, price, and available seats.
using System;

namespace AirlineCaseStudy
{
  class Flight
  {
    private int flightId;
    private string airlineName;
    private string source;
    private string destination;
    private decimal price;
    private DateTime departureTime;
    private DateTime arrivalTime;
    private int availableSeats;
    private string flightNumber;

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

    public string AirlineName
    {
      get { return airlineName; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Airline name cannot be empty.");
        airlineName = value;
      }
    }

    public string Source
    {
      get { return source; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Source cannot be empty.");
        source = value;
      }
    }

    public string Destination
    {
      get { return destination; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Destination cannot be empty.");
        destination = value;
      }
    }

    public decimal Price
    {
      get { return price; }
      set
      {
        if (value < 0)
          throw new ArgumentException("Price cannot be negative.");
        price = value;
      }
    }

    public DateTime DepartureTime
    {
      get { return departureTime; }
      set { departureTime = value; }
    }

    public DateTime ArrivalTime
    {
      get { return arrivalTime; }
      set { arrivalTime = value; }
    }

    public int AvailableSeats
    {
      get { return availableSeats; }
      set
      {
        if (value < 0)
          throw new ArgumentException("Available seats cannot be negative.");
        availableSeats = value;
      }
    }

    public string FlightNumber
    {
      get { return flightNumber; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Flight number cannot be empty.");
        flightNumber = value;
      }
    }

    // Constructor
    public Flight(int flightId, string airlineName, string source, string destination, decimal price,
                  DateTime departureTime, DateTime arrivalTime, int availableSeats, string flightNumber)
    {
      FlightId = flightId;
      AirlineName = airlineName;
      Source = source;
      Destination = destination;
      Price = price;
      DepartureTime = departureTime;
      ArrivalTime = arrivalTime;
      AvailableSeats = availableSeats;
      FlightNumber = flightNumber;
    }

    // Legacy constructor for backward compatibility
    public Flight(int flightId, string airlineName, string source, string destination, decimal price)
      : this(flightId, airlineName, source, destination, price, DateTime.Now.AddHours(2),
             DateTime.Now.AddHours(4), 100, $"FL{flightId:D3}")
    {
    }

    public TimeSpan Duration => ArrivalTime - DepartureTime;

    public override string ToString()
    {
      return $"{FlightNumber} - {AirlineName}: {Source} to {Destination} | {DepartureTime:HH:mm} - {ArrivalTime:HH:mm} | {Price:C} | Seats: {AvailableSeats}";
    }
  }
}
