using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AirlineCaseStudy
{
  // Abstract class
  public abstract class AbstractAirlineService : IFlightOperations
  {
    // public fields like beginner
    public string connectionString;
    public string airlineName;

    // Constructor
    public AbstractAirlineService()
    {
      connectionString = "Server=localhost,1433;Database=AirlineDB;User Id=sa;Password=StrongPassword@123;TrustServerCertificate=True;";
      airlineName = "Default Airline";
    }

    // Abstract method
    public abstract void bookFlight(string flightId, string passengerName);

    // Virtual method
    public virtual void cancelFlight(string bookingId)
    {
      Console.WriteLine("Cancelling flight for booking ID: " + bookingId);
    }

    public virtual void updateFlight(string flightId, string newDetails)
    {
      Console.WriteLine("Updating flight " + flightId + " with details: " + newDetails);
    }

    public virtual void getFlightDetails(string flightId)
    {
      Console.WriteLine("Getting details for flight ID: " + flightId);
    }

    public virtual void searchFlights(string source, string destination)
    {
      Console.WriteLine("Searching flights from " + source + " to " + destination);
    }

    // Virtual function for displaying flights
    public virtual void displayFlights()
    {
      SqlConnection connection = new SqlConnection(connectionString);

      try
      {
        connection.Open();

        string query = "SELECT * FROM Flights";

        SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

        DataTable dt = new DataTable();

        adapter.Fill(dt);

        Console.WriteLine("Available Flights");

        foreach (DataRow row in dt.Rows)
        {
          Console.Write("Flight ID: ");
          Console.WriteLine(row["FlightId"]);
          Console.Write("Airline: ");
          Console.WriteLine(row["AirlineName"]);
          Console.Write("From: ");
          Console.WriteLine(row["Source"]);
          Console.Write("To: ");
          Console.WriteLine(row["Destination"]);
          Console.Write("Price: ");
          Console.WriteLine(row["Price"]);
          Console.WriteLine("-----------------------------");
        }
      }
      catch (Exception ex)
      {
        Console.WriteLine("Error: " + ex.Message);
      }
      finally
      {
        connection.Close();
      }
    }
  }
}