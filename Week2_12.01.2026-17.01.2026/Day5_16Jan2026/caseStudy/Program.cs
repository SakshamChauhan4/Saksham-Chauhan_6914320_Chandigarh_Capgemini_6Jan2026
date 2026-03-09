using System;

namespace AirlineCaseStudy
{
    class Program
    {
        static void Main(string[] args)
        {
            // OBJECT creation - using the sealed class
            AirlineService airlineService = new AirlineService();

            // Demonstrating properties (encapsulation)
            airlineService.airlineName = "SkyHigh Airlines";
            airlineService.serviceVersion = "2.0";
            Console.WriteLine("Airline: " + airlineService.airlineName + ", Version: " + airlineService.serviceVersion);

            // Demonstrating polymorphism and virtual functions
            airlineService.displayFlights();

            // Demonstrating interface methods
            airlineService.bookFlight("FL123", "John Doe");
            airlineService.cancelFlight("BK456");
            airlineService.checkIn("BK456");
            airlineService.getBoardingPass("BK456");

            // Using interface references for polymorphism
            IFlightOperations flightOps = airlineService;
            flightOps.searchFlights("NYC", "LA");

            IPassengerServices passengerSvc = airlineService;
            passengerSvc.updatePassengerInfo("P789", "New Email");

            Console.ReadLine();
        }
    }
}