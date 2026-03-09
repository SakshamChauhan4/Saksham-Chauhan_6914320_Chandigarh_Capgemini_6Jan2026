// IPaymentService.cs - Interface for payment service operations
// This interface defines the contract for managing payment operations,
// including processing payments, refunds, and retrieving payment information.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  interface IPaymentService
  {
    void ProcessPayment(string bookingId, decimal amount, PaymentMethod paymentMethod);
    void RefundPayment(string bookingId, decimal amount);
    Payment? GetPayment(string bookingId);
    List<Payment> GetPaymentsByPassenger(string passengerName);
    void DisplayPayments();
  }
}