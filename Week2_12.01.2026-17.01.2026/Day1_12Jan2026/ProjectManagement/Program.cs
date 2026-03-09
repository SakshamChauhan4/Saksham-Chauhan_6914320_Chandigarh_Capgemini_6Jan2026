// Program.cs - Main entry point for the Airline Management System
// This file contains the console application that provides a menu-driven interface
// for managing flights, bookings, payments, and flight tracking.
// It initializes all services and handles user input for various operations.
using System;

namespace AirlineCaseStudy
{
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize services
            IAirlineService airlineService = new AirlineService();
            IBookingService bookingService = new BookingService(airlineService);
            IPaymentService paymentService = new PaymentService(bookingService);
            IFlightRadarService flightRadarService = new FlightRadarService(airlineService);

            bool exit = false;

            Console.WriteLine("=====================================");
            Console.WriteLine("   Airline Management System");
            Console.WriteLine("=====================================");

            while (!exit)
            {
                Console.WriteLine("\nMain Menu:");
                Console.WriteLine("1. Display All Flights");
                Console.WriteLine("2. Search Flights");
                Console.WriteLine("3. Book a Flight");
                Console.WriteLine("4. View Bookings");
                Console.WriteLine("5. Cancel Booking");
                Console.WriteLine("6. Process Payment");
                Console.WriteLine("7. View Payments");
                Console.WriteLine("8. Track Flight (Flight Radar)");
                Console.WriteLine("9. View Flight Map");
                Console.WriteLine("10. Stop Tracking Flight");
                Console.WriteLine("11. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();
                if (choice == null) continue;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            airlineService.DisplayFlights();
                            break;
                        case "2":
                            SearchFlights(airlineService);
                            break;
                        case "3":
                            BookFlight(airlineService, bookingService, paymentService);
                            break;
                        case "4":
                            bookingService.DisplayBookings();
                            break;
                        case "5":
                            CancelBooking(bookingService, paymentService);
                            break;
                        case "6":
                            ProcessPayment(bookingService, paymentService);
                            break;
                        case "7":
                            paymentService.DisplayPayments();
                            break;
                        case "8":
                            TrackFlight(flightRadarService);
                            break;
                        case "9":
                            flightRadarService.DisplayFlightMap();
                            break;
                        case "10":
                            StopTrackingFlight(flightRadarService);
                            break;
                        case "11":
                            exit = true;
                            Console.WriteLine("Thank you for using Airline Management System!");
                            break;
                        default:
                            Console.WriteLine("Invalid option. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                if (!exit)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        static void SearchFlights(IAirlineService airlineService)
        {
            Console.Write("Enter source city: ");
            string source = Console.ReadLine();
            Console.Write("Enter destination city: ");
            string destination = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination))
            {
                Console.WriteLine("Source and destination cannot be empty.");
                return;
            }

            var flights = airlineService.SearchFlights(source, destination);

            if (flights.Count == 0)
            {
                Console.WriteLine("No flights found for the given route.");
            }
            else
            {
                Console.WriteLine($"Found {flights.Count} flight(s):");
                foreach (var flight in flights)
                {
                    Console.WriteLine(flight.ToString());
                }
            }
        }

        static void BookFlight(IAirlineService airlineService, IBookingService bookingService, IPaymentService paymentService)
        {
            Console.Write("Enter flight ID: ");
            if (!int.TryParse(Console.ReadLine(), out int flightId))
            {
                Console.WriteLine("Invalid flight ID.");
                return;
            }

            var flight = airlineService.GetFlightById(flightId);
            if (flight == null)
            {
                Console.WriteLine("Flight not found.");
                return;
            }

            Console.Write("Enter passenger name: ");
            string passengerName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(passengerName))
            {
                Console.WriteLine("Passenger name cannot be empty.");
                return;
            }

            Console.Write("Enter number of seats: ");
            if (!int.TryParse(Console.ReadLine(), out int seats))
            {
                Console.WriteLine("Invalid number of seats.");
                return;
            }

            bookingService.CreateBooking(flightId, passengerName, seats);

            // Auto-process payment
            var booking = bookingService.GetBookingsByPassenger(passengerName).LastOrDefault();
            if (booking != null)
            {
                decimal amount = flight.Price * seats;
                paymentService.ProcessPayment(booking.BookingId, amount, PaymentMethod.CreditCard);
            }
        }

        static void CancelBooking(IBookingService bookingService, IPaymentService paymentService)
        {
            Console.Write("Enter booking ID: ");
            string bookingId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(bookingId))
            {
                Console.WriteLine("Booking ID cannot be empty.");
                return;
            }

            bookingService.CancelBooking(bookingId);

            // Process refund
            var payment = paymentService.GetPayment(bookingId);
            if (payment != null)
            {
                paymentService.RefundPayment(bookingId, payment.Amount);
            }
        }

        static void ProcessPayment(IBookingService bookingService, IPaymentService paymentService)
        {
            Console.Write("Enter booking ID: ");
            string bookingId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(bookingId))
            {
                Console.WriteLine("Booking ID cannot be empty.");
                return;
            }

            if (!bookingService.ValidateBooking(bookingId))
            {
                Console.WriteLine("Invalid booking.");
                return;
            }

            decimal amount = ((BookingService)bookingService).CalculateTotalAmount(bookingId);

            Console.Write("Enter payment method (CreditCard/DebitCard/PayPal/BankTransfer/Cash): ");
            string paymentMethodInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(paymentMethodInput))
            {
                Console.WriteLine("Payment method cannot be empty.");
                return;
            }

            PaymentMethod paymentMethod;
            if (!Enum.TryParse(paymentMethodInput, out paymentMethod))
            {
                Console.WriteLine("Invalid payment method.");
                return;
            }

            paymentService.ProcessPayment(bookingId, amount, paymentMethod);
        }

        static void TrackFlight(IFlightRadarService flightRadarService)
        {
            Console.Write("Enter flight number to track: ");
            string flightNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(flightNumber))
            {
                Console.WriteLine("Flight number cannot be empty.");
                return;
            }

            try
            {
                flightRadarService.TrackFlight(flightNumber.ToUpper());
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error tracking flight: {ex.Message}");
            }
        }

        static void StopTrackingFlight(IFlightRadarService flightRadarService)
        {
            Console.Write("Enter flight number to stop tracking: ");
            string flightNumber = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(flightNumber))
            {
                Console.WriteLine("Flight number cannot be empty.");
                return;
            }

            flightRadarService.StopTrackingFlight(flightNumber.ToUpper());
        }
    }
}