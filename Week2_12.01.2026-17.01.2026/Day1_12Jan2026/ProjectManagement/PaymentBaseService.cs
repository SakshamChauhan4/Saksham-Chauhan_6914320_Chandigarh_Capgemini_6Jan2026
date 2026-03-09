// PaymentBaseService.cs - Abstract base class for payment services
// This class defines the contract for payment operations and provides a base implementation.
// It implements the IPaymentService interface with abstract methods for payment processing.
using System.Collections.Generic;

namespace AirlineCaseStudy
{
  abstract class PaymentBaseService : IPaymentService
  {
    // Interface implementation
    public abstract void ProcessPayment(string bookingId, decimal amount, PaymentMethod paymentMethod);
    public abstract void RefundPayment(string bookingId, decimal amount);
    public abstract Payment GetPayment(string bookingId);
    public abstract List<Payment> GetPaymentsByPassenger(string passengerName);
    public abstract void DisplayPayments();

    // Additional abstract methods
    public abstract bool ValidatePayment(string paymentId);
    public abstract decimal GetTotalPaymentsByPassenger(string passengerName);
    public abstract void UpdatePaymentStatus(string paymentId, PaymentStatus status);
    public abstract List<Payment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate);
    public abstract void GeneratePaymentReceipt(string paymentId);
  }
}