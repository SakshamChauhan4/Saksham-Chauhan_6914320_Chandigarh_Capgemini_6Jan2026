// FlightPosition.cs - Struct representing a flight's geographical position
// This struct holds flight position data including flight number, latitude, longitude,
// altitude, speed, and heading for tracking purposes.
using System;

namespace AirlineCaseStudy
{
  struct FlightPosition
  {
    private string flightNumber;
    private double latitude;
    private double longitude;
    private double altitude;
    private double speed;
    private string status;
    private DateTime lastUpdate;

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

    public double Latitude
    {
      get { return latitude; }
      set
      {
        if (value < -90 || value > 90)
          throw new ArgumentException("Latitude must be between -90 and 90.");
        latitude = value;
      }
    }

    public double Longitude
    {
      get { return longitude; }
      set
      {
        if (value < -180 || value > 180)
          throw new ArgumentException("Longitude must be between -180 and 180.");
        longitude = value;
      }
    }

    public double Altitude
    {
      get { return altitude; }
      set
      {
        if (value < 0)
          throw new ArgumentException("Altitude cannot be negative.");
        altitude = value;
      }
    }

    public double Speed
    {
      get { return speed; }
      set
      {
        if (value < 0)
          throw new ArgumentException("Speed cannot be negative.");
        speed = value;
      }
    }

    public string Status
    {
      get { return status; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Status cannot be empty.");
        status = value;
      }
    }

    public DateTime LastUpdate
    {
      get { return lastUpdate; }
      set { lastUpdate = value; }
    }

    public FlightPosition(string flightNumber, double latitude, double longitude,
                         double altitude, double speed, string status)
    {
      FlightNumber = flightNumber;
      Latitude = latitude;
      Longitude = longitude;
      Altitude = altitude;
      Speed = speed;
      Status = status;
      LastUpdate = DateTime.Now;
    }

    public override string ToString()
    {
      return $"{FlightNumber} | Lat: {Latitude:F4} | Lon: {Longitude:F4} | Alt: {Altitude:F0}ft | Speed: {Speed:F0}kts | Status: {Status} | Updated: {LastUpdate:HH:mm:ss}";
    }
  }
}