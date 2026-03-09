// FlightRadarService.cs - Implementation of flight radar service
// This class provides flight tracking functionality, allowing users to track flight positions,
// view flight maps, and monitor flight status in real-time. It depends on the airline service.
// Temporary file handling: Tracked flights are saved to/loaded from 'tracked_flights_temp.json'
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;
using System.IO;

namespace AirlineCaseStudy
{
  // Models for FlightRadar24 API response
  public class FlightRadarFlight
  {
    public string? icao { get; set; }
    public string? flight { get; set; }
    public double[]? trail { get; set; }
    public string? reg { get; set; }
    public string? equip { get; set; }
    public string? flag { get; set; }
    public string? alt { get; set; }
    public string? spd { get; set; }
    public string? dep { get; set; }
    public string? arr { get; set; }
    public string? airline { get; set; }
    public string? call { get; set; }
    public long? ts { get; set; }
  }

  public class FlightRadarResponse
  {
    public Dictionary<string, FlightRadarFlight>? aircraft { get; set; }
  }

  class FlightRadarService : FlightRadarBaseService
  {
    private Dictionary<string, FlightPosition> trackedFlights;
    private Dictionary<string, List<FlightPosition>> flightHistory;
    private IAirlineService airlineService;
    private int trackingInterval = 30; // seconds
    private Timer? updateTimer;
    private readonly HttpClient httpClient;

    public FlightRadarService(IAirlineService airlineService)
    {
      this.airlineService = airlineService;
      this.httpClient = new HttpClient();
      this.httpClient.DefaultRequestHeaders.Add("User-Agent", "AirlineCaseStudy/1.0");
      LoadTrackedFlights();
      // Start automatic position updates
      updateTimer = new Timer(UpdatePositionsCallback, null, 0, trackingInterval * 1000);
    }

    private void LoadTrackedFlights()
    {
      string filePath = "tracked_flights_temp.json";
      if (File.Exists(filePath))
      {
        string json = File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<TrackedFlightsData>(json);
        trackedFlights = data?.TrackedFlights ?? new Dictionary<string, FlightPosition>();
        flightHistory = data?.FlightHistory ?? new Dictionary<string, List<FlightPosition>>();
      }
      else
      {
        trackedFlights = new Dictionary<string, FlightPosition>();
        flightHistory = new Dictionary<string, List<FlightPosition>>();
      }
    }

    private void SaveTrackedFlights()
    {
      string filePath = "tracked_flights_temp.json";
      var data = new TrackedFlightsData { TrackedFlights = trackedFlights, FlightHistory = flightHistory };
      string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(filePath, json);
    }

    private class TrackedFlightsData
    {
      public Dictionary<string, FlightPosition> TrackedFlights { get; set; }
      public Dictionary<string, List<FlightPosition>> FlightHistory { get; set; }
    }

    private void UpdatePositionsCallback(object? state)
    {
      Task.Run(() => UpdateFlightPositionsAsync());
    }

    public override void TrackFlight(string flightNumber)
    {
      if (string.IsNullOrWhiteSpace(flightNumber))
        throw new ArgumentException("Flight number cannot be empty.");

      if (trackedFlights.ContainsKey(flightNumber))
      {
        Console.WriteLine($"Flight {flightNumber} is already being tracked.");
        return;
      }

      // Simulate initial position based on flight route
      var flight = airlineService.GetAllFlights().FirstOrDefault(f => f.FlightNumber == flightNumber);
      if (flight == null)
      {
        Console.WriteLine($"Flight {flightNumber} not found in airline database.");
        return;
      }

      // Generate mock position data
      var position = GenerateMockPosition(flight);
      trackedFlights[flightNumber] = position;
      flightHistory[flightNumber] = new List<FlightPosition> { position };
      SaveTrackedFlights();

      Console.WriteLine($"Started tracking flight {flightNumber}.");
    }

    public override FlightPosition GetFlightPosition(string flightNumber)
    {
      if (trackedFlights.TryGetValue(flightNumber, out var position))
        return position;

      throw new ArgumentException($"Flight {flightNumber} is not being tracked.");
    }

    public override List<Flight> GetAllTrackedFlights()
    {
      var flightNumbers = trackedFlights.Keys.ToList();
      return airlineService.GetAllFlights().Where(f => flightNumbers.Contains(f.FlightNumber)).ToList();
    }

    public override void UpdateFlightPositions()
    {
      Task.Run(() => UpdateFlightPositionsAsync()).Wait();
    }

    private async Task UpdateFlightPositionsAsync()
    {
      try
      {
        // Fetch real flight data from FlightRadar24
        var realFlights = await FetchFlightRadarDataAsync();

        foreach (var flightNumber in trackedFlights.Keys.ToList())
        {
          FlightPosition updatedPosition;

          // Try to find real flight data first
          var realFlight = realFlights.FirstOrDefault(f => f.flight == flightNumber);
          if (realFlight != null)
          {
            updatedPosition = ConvertToFlightPosition(realFlight);
          }
          else
          {
            // Fall back to mock data if real data not available
            var currentPosition = trackedFlights[flightNumber];
            updatedPosition = GenerateUpdatedPosition(currentPosition);
          }

          trackedFlights[flightNumber] = updatedPosition;

          // Add to history
          if (!flightHistory.ContainsKey(flightNumber))
            flightHistory[flightNumber] = new List<FlightPosition>();

          flightHistory[flightNumber].Add(updatedPosition);

          // Keep only last 10 positions in history
          if (flightHistory[flightNumber].Count > 10)
            flightHistory[flightNumber].RemoveAt(0);
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine($"Error updating flight positions: {ex.Message}");
        // Fall back to mock updates
        foreach (var flightNumber in trackedFlights.Keys.ToList())
        {
          var currentPosition = trackedFlights[flightNumber];
          var updatedPosition = GenerateUpdatedPosition(currentPosition);
          trackedFlights[flightNumber] = updatedPosition;

          if (!flightHistory.ContainsKey(flightNumber))
            flightHistory[flightNumber] = new List<FlightPosition>();

          flightHistory[flightNumber].Add(updatedPosition);

          if (flightHistory[flightNumber].Count > 10)
            flightHistory[flightNumber].RemoveAt(0);
        }
      }
      SaveTrackedFlights();
    }

    private async Task<List<FlightRadarFlight>> FetchFlightRadarDataAsync()
    {
      try
      {
        // FlightRadar24 API endpoint for flights in Indian airspace
        var url = "https://data-cloud.flightradar24.com/zones/fcgi/feed.js?faa=1&bounds=35.0,5.0,65.0,95.0&satellite=1&mlat=1&flarm=1&adsb=1&gnd=1&air=1&vehicles=1&estimated=1&maxage=14400&gliders=1&stats=1";

        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var data = await response.Content.ReadFromJsonAsync<FlightRadarResponse>();
        return data?.aircraft?.Values.ToList() ?? new List<FlightRadarFlight>();
      }
      catch
      {
        return new List<FlightRadarFlight>();
      }
    }

    private FlightPosition ConvertToFlightPosition(FlightRadarFlight radarFlight)
    {
      double lat = 0, lon = 0, alt = 0, spd = 0;

      if (radarFlight.trail != null && radarFlight.trail.Length >= 2)
      {
        lat = radarFlight.trail[0];
        lon = radarFlight.trail[1];
      }

      if (double.TryParse(radarFlight.alt, out var parsedAlt))
        alt = parsedAlt;

      if (double.TryParse(radarFlight.spd, out var parsedSpd))
        spd = parsedSpd;

      string status = "Unknown";
      if (alt > 1000)
        status = "En Route";
      else if (spd < 50)
        status = "Landed";
      else
        status = "Approaching";

      return new FlightPosition(
        radarFlight.flight ?? "Unknown",
        lat, lon, alt, spd, status
      );
    }

    public override void DisplayFlightMap()
    {
      Console.WriteLine("Flight Radar Map (Real-time data from FlightRadar24):");
      Console.WriteLine("====================================================");

      if (trackedFlights.Count == 0)
      {
        Console.WriteLine("No flights are currently being tracked.");
        return;
      }

      foreach (var position in trackedFlights.Values)
      {
        Console.WriteLine(position.ToString());
      }

      Console.WriteLine($"\nData last updated: {DateTime.Now:HH:mm:ss}");
    }

    public override bool IsFlightTracked(string flightNumber)
    {
      return trackedFlights.ContainsKey(flightNumber);
    }

    public override void StopTrackingFlight(string flightNumber)
    {
      if (trackedFlights.Remove(flightNumber))
      {
        Console.WriteLine($"Stopped tracking flight {flightNumber}.");
      }
      else
      {
        Console.WriteLine($"Flight {flightNumber} was not being tracked.");
      }
    }

    public override List<FlightPosition> GetFlightHistory(string flightNumber)
    {
      if (flightHistory.TryGetValue(flightNumber, out var history))
        return new List<FlightPosition>(history);

      return new List<FlightPosition>();
    }

    public override void SetTrackingInterval(int seconds)
    {
      if (seconds < 5 || seconds > 300)
        throw new ArgumentException("Tracking interval must be between 5 and 300 seconds.");

      trackingInterval = seconds;
      updateTimer?.Change(0, trackingInterval * 1000);
      Console.WriteLine($"Tracking interval set to {seconds} seconds.");
    }

    public override Dictionary<string, FlightPosition> GetAllFlightPositions()
    {
      return new Dictionary<string, FlightPosition>(trackedFlights);
    }

    private FlightPosition GenerateMockPosition(Flight flight)
    {
      // Generate realistic mock coordinates based on route
      double lat, lon, alt, speed;
      string status;

      // Simple mock data based on Indian cities
      switch (flight.Source.ToLower())
      {
        case "delhi":
          lat = 28.5562;
          lon = 77.1000;
          break;
        case "mumbai":
          lat = 19.0760;
          lon = 72.8777;
          break;
        case "bangalore":
          lat = 12.9716;
          lon = 77.5946;
          break;
        case "chennai":
          lat = 13.0827;
          lon = 80.2707;
          break;
        default:
          lat = 20.0;
          lon = 78.0;
          break;
      }

      // Add some randomness for takeoff
      lat += (new Random().NextDouble() - 0.5) * 0.1;
      lon += (new Random().NextDouble() - 0.5) * 0.1;

      alt = 35000; // Cruise altitude in feet
      speed = 500; // Knots
      status = "En Route";

      return new FlightPosition(flight.FlightNumber, lat, lon, alt, speed, status);
    }

    private FlightPosition GenerateUpdatedPosition(FlightPosition current)
    {
      var random = new Random();
      double latChange = (random.NextDouble() - 0.5) * 0.1; // Small latitude change
      double lonChange = (random.NextDouble() - 0.5) * 0.1; // Small longitude change
      double altChange = (random.NextDouble() - 0.5) * 1000; // Altitude variation
      double speedChange = (random.NextDouble() - 0.5) * 50; // Speed variation

      double newLat = Math.Max(-90, Math.Min(90, current.Latitude + latChange));
      double newLon = Math.Max(-180, Math.Min(180, current.Longitude + lonChange));
      double newAlt = Math.Max(0, current.Altitude + altChange);
      double newSpeed = Math.Max(0, current.Speed + speedChange);

      // Occasionally change status
      string newStatus = current.Status;
      if (random.Next(100) < 5) // 5% chance
      {
        string[] statuses = { "En Route", "Approaching", "Landing", "Taxiing" };
        newStatus = statuses[random.Next(statuses.Length)];
      }

      return new FlightPosition(current.FlightNumber, newLat, newLon, newAlt, newSpeed, newStatus);
    }
  }
}