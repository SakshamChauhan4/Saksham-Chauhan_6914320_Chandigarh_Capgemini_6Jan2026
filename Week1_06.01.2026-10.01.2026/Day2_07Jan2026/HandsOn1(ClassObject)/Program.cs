using System;

namespace AirlineCaseStudy
{
    class Program
    {
        static void Main(string[] args)
        {
            // OBJECT creation
            AirlineService airlineService = new AirlineService();

            // Method call
            airlineService.DisplayFlights();

            Console.ReadLine();
        }
    }
}