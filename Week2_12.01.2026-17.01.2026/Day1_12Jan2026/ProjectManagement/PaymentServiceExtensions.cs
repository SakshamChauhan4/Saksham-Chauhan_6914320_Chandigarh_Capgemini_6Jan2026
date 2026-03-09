// PaymentServiceExtensions.cs - Extension methods for PaymentService (partial class)
// This file contains additional methods for the PaymentService class,
// providing extended functionality for payment operations.
using System;
using System.Collections.Generic;
using System.Linq;

namespace AirlineCaseStudy
{
  partial class PaymentService : PaymentBaseService
  {
    // Additional methods in partial class

    public void ApplyDiscount(string bookingId, decimal discountAmount)
    {
      var payment = GetPayment(bookingId);
      if (payment != null && payment.Status == PaymentStatus.Completed)
      {
        payment.Amount -= discountAmount;
        Console.WriteLine($"Discount applied to booking {bookingId}, new amount: {payment.Amount:C}");
      }
    }

    public Dictionary<string, List<Payment>> GetPaymentsGroupedByMethod()
    {
      return payments.GroupBy(p => p.PaymentMethod.ToString())
                     .ToDictionary(g => g.Key, g => g.ToList());
    }
  }
}