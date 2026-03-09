// PaymentService.cs - Implementation of payment service (partial class)
// This class handles payment processing operations including creating payments,
// viewing payments, and processing transactions. It depends on the booking service.
// Temporary file handling: Payments are saved to/loaded from 'payments_temp.json'
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

namespace AirlineCaseStudy
{
  partial class PaymentService : PaymentBaseService
  {
    private List<Payment> payments;
    private Dictionary<string, Payment> paymentLookup;
    private IBookingService bookingService;

    public PaymentService(IBookingService bookingService)
    {
      this.bookingService = bookingService;
      LoadPayments();
    }

    private void LoadPayments()
    {
      string filePath = "payments_temp.json";
      if (File.Exists(filePath))
      {
        string json = File.ReadAllText(filePath);
        payments = JsonSerializer.Deserialize<List<Payment>>(json) ?? new List<Payment>();
        paymentLookup = payments.ToDictionary(p => p.PaymentId);
      }
      else
      {
        payments = new List<Payment>();
        paymentLookup = new Dictionary<string, Payment>();
      }
    }

    private void SavePayments()
    {
      string filePath = "payments_temp.json";
      string json = JsonSerializer.Serialize(payments, new JsonSerializerOptions { WriteIndented = true });
      File.WriteAllText(filePath, json);
    }

    public override void ProcessPayment(string bookingId, decimal amount, PaymentMethod paymentMethod)
    {
      if (!bookingService.ValidateBooking(bookingId))
        throw new ArgumentException("Invalid booking.");

      string paymentId = $"PY{DateTime.Now:yyyyMMddHHmmss}{payments.Count + 1}";
      var payment = new Payment(paymentId, bookingId, amount, paymentMethod);
      payments.Add(payment);
      paymentLookup[paymentId] = payment;
      SavePayments();

      Console.WriteLine($"Payment processed successfully. Payment ID: {paymentId}");
    }

    public override void RefundPayment(string bookingId, decimal amount)
    {
      var payment = GetPayment(bookingId);
      if (payment == null)
        throw new ArgumentException("Payment not found.");

      if (payment.Status != PaymentStatus.Completed)
        throw new InvalidOperationException("Cannot refund non-completed payment.");

      payment.Status = PaymentStatus.Refunded;
      SavePayments();
      Console.WriteLine($"Refund processed for booking {bookingId}, amount: {amount:C}");
    }

    public override Payment? GetPayment(string bookingId)
    {
      return payments.FirstOrDefault(p => p.BookingId == bookingId);
    }

    public Payment? GetPaymentById(string paymentId)
    {
      return paymentLookup.TryGetValue(paymentId, out var payment) ? payment : null;
    }

    public override List<Payment> GetPaymentsByPassenger(string passengerName)
    {
      var bookings = bookingService.GetBookingsByPassenger(passengerName);
      var bookingIds = bookings.Select(b => b.BookingId).ToList();
      return payments.Where(p => bookingIds.Contains(p.BookingId)).ToList();
    }

    public override void DisplayPayments()
    {
      Console.WriteLine("All Payments:");
      Console.WriteLine("=============");

      foreach (var payment in payments)
      {
        Console.WriteLine(payment.ToString());
        Console.WriteLine("-----------------------------");
      }
    }

    public override bool ValidatePayment(string paymentId)
    {
      var payment = payments.FirstOrDefault(p => p.PaymentId == paymentId);
      return payment != null && payment.Status == PaymentStatus.Completed;
    }

    public override decimal GetTotalPaymentsByPassenger(string passengerName)
    {
      var passengerPayments = GetPaymentsByPassenger(passengerName);
      return passengerPayments.Where(p => p.Status == PaymentStatus.Completed).Sum(p => p.Amount);
    }

    public override void UpdatePaymentStatus(string paymentId, PaymentStatus status)
    {
      var payment = payments.FirstOrDefault(p => p.PaymentId == paymentId);
      if (payment != null)
        payment.Status = status;
    }

    public override List<Payment> GetPaymentsByDateRange(DateTime startDate, DateTime endDate)
    {
      return payments.Where(p => p.PaymentDate >= startDate && p.PaymentDate <= endDate).ToList();
    }

    public override void GeneratePaymentReceipt(string paymentId)
    {
      var payment = payments.FirstOrDefault(p => p.PaymentId == paymentId);
      if (payment != null)
        Console.WriteLine($"Payment receipt generated for {paymentId}: {payment.ToString()}");
    }
  }
}