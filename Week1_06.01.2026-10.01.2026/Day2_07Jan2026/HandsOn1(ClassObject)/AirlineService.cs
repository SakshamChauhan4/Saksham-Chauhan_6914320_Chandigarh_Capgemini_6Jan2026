using System;
using Microsoft.Data.SqlClient;
using System.Data;

namespace AirlineCaseStudy
{
  class AirlineService
  {
    private string connectionString;

    public AirlineService()
    {
      connectionString = "Server=localhost,1433;Database=AirlineDB;User Id=sa;Password=StrongPassword@123;TrustServerCertificate=True;";
    }

    public void DisplayFlights()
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