// Payment.cs - Model class representing a payment transaction
// This class holds payment details including payment ID, booking ID, amount,
// payment method, and payment status.
using System;

namespace AirlineCaseStudy
{
  class Payment
  {
    private string paymentId;
    private string bookingId;
    private decimal amount;
    private PaymentMethod paymentMethod;
    private DateTime paymentDate;
    private PaymentStatus status;

    public string PaymentId
    {
      get { return paymentId; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Payment ID cannot be empty.");
        paymentId = value;
      }
    }

    public string BookingId
    {
      get { return bookingId; }
      set
      {
        if (string.IsNullOrWhiteSpace(value))
          throw new ArgumentException("Booking ID cannot be empty.");
        bookingId = value;
      }
    }

    public decimal Amount
    {
      get { return amount; }
      set
      {
        if (value < 0)
          throw new ArgumentException("Amount cannot be negative.");
        amount = value;
      }
    }

    public PaymentMethod PaymentMethod
    {
      get { return paymentMethod; }
      set { paymentMethod = value; }
    }

    public DateTime PaymentDate
    {
      get { return paymentDate; }
      set { paymentDate = value; }
    }

    public PaymentStatus Status
    {
      get { return status; }
      set { status = value; }
    }

    public Payment(string paymentId, string bookingId, decimal amount, PaymentMethod paymentMethod)
    {
      this.paymentId = paymentId;
      this.bookingId = bookingId;
      this.amount = amount;
      this.paymentMethod = paymentMethod;
      this.paymentDate = DateTime.Now;
      this.status = PaymentStatus.Completed;
    }

    public override string ToString()
    {
      return $"Payment ID: {PaymentId} | Booking: {BookingId} | Amount: {Amount:C} | Method: {PaymentMethod} | Date: {PaymentDate:yyyy-MM-dd HH:mm} | Status: {Status}";
    }
  }

  enum PaymentStatus
  {
    Completed,
    Pending,
    Refunded,
    Failed
  }

  enum PaymentMethod
  {
    CreditCard,
    DebitCard,
    PayPal,
    BankTransfer,
    Cash
  }
}