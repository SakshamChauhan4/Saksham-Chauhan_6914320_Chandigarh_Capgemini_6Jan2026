// AirlineService.cs - Implementation of the airline service
// This class manages flight data, including displaying and searching flights.
// It provides methods to interact with flight information and inherits from AirlineBaseService.
// Temporary file handling: Flights are saved to/loaded from 'flights_temp.json'
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace AirlineCaseStudy
{
  class AirlineService : AirlineBaseService
  {
    private List<Flight> flights;

    public AirlineService()
    {
      LoadFlights();
    }

    private void LoadFlights()
    {
      string filePath = "flights_temp.json";
      if (File.Exists(filePath))
      {
        string json = File.ReadAllText(filePath);
        flights = JsonSerializer.Deserialize<List<Flight>>(json) ?? new List<Flight>();
      }
      else
      {
        // Default flights
        flights = new List<Flight>
        {
          new Flight(1, "Air India", "Delhi", "Mumbai", 5000.00m, DateTime.Now.AddHours(2), DateTime.Now.AddHours(4), 150, "AI101"),
          new Flight(2, "Indigo", "Mumbai", "Bangalore", 4000.00m, DateTime.Now.AddHours(3), DateTime.Now.AddHours(5), 120, "6E202"),
          new Flight(3, "SpiceJet", "Bangalore", "Chennai", 3000.00m, DateTime.Now.AddHours(4), DateTime.Now.AddHours(6), 100, "SG303"),
          new Flight(4, "Vistara", "Delhi", "Bangalore", 6000.00m, DateTime.Now.AddHours(1), DateTime.Now.AddHours(3.5), 80, "UK404")
        };
      }
    }

    private void SaveFlights()
    {
      string filePath = "flights_temp.json";
      string json = JsonSerializer.Serialize(flights, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(filePath, json);
    }

    public override void Save()
    {
      SaveFlights();
    }

    public override void DisplayFlights()
    {
      Console.WriteLine("Available Flights:");
      Console.WriteLine("==================");

      foreach (var flight in flights)
      {
        Console.WriteLine(flight.ToString());
        Console.WriteLine("-----------------------------");
      }
    }

    public override List<Flight> GetAllFlights()
    {
      return new List<Flight>(flights);
    }

    public override Flight GetFlightById(int flightId)
    {
      return flights.FirstOrDefault(f => f.FlightId == flightId);
    }

    public override List<Flight> SearchFlights(string source, string destination)
    {
      return flights.Where(f => f.Source.Equals(source, StringComparison.OrdinalIgnoreCase) &&
                                f.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public override bool BookFlight(int flightId, int seats)
    {
      var flight = GetFlightById(flightId);
      if (flight == null)
      {
        Console.WriteLine("Flight not found.");
        return false;
      }

      if (flight.AvailableSeats < seats)
      {
        Console.WriteLine("Not enough seats available.");
        return false;
      }

      flight.AvailableSeats -= seats;
      SaveFlights();
      Console.WriteLine($"Successfully booked {seats} seat(s) on flight {flight.FlightNumber}.");
      return true;
    }

    public override void AddFlight(Flight flight)
    {
      if (flight == null)
        throw new ArgumentNullException(nameof(flight));

      if (flights.Any(f => f.FlightId == flight.FlightId))
        throw new ArgumentException("Flight with this ID already exists.");

      flights.Add(flight);
      SaveFlights();
      Console.WriteLine($"Flight {flight.FlightNumber} added successfully.");
    }

    public override void RemoveFlight(int flightId)
    {
      var flight = GetFlightById(flightId);
      if (flight == null)
      {
        Console.WriteLine("Flight not found.");
        return;
      }

      flights.Remove(flight);
      SaveFlights();
      Console.WriteLine($"Flight {flight.FlightNumber} removed successfully.");
    }
  }
}
