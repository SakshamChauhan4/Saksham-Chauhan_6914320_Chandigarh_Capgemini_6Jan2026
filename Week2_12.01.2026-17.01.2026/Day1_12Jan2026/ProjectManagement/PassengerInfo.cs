// PassengerInfo.cs - Struct representing passenger information
// This struct holds passenger details including name, email, and phone number
// used in booking and payment operations.
using System;

namespace AirlineCaseStudy
{
  struct PassengerInfo
  {
    public string Name { get; }
    public string Email { get; }
    public string Phone { get; }

    public PassengerInfo(string name, string email, string phone)
    {
      Name = name ?? throw new ArgumentNullException(nameof(name));
      Email = email ?? throw new ArgumentNullException(nameof(email));
      Phone = phone ?? throw new ArgumentNullException(nameof(phone));
    }

    public override string ToString()
    {
      return $"{Name} | {Email} | {Phone}";
    }
  }
}