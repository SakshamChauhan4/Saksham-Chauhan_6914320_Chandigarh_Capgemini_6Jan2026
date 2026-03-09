using System;

namespace AirlineCaseStudy
{
  // Interface 2: IPassengerServices with at least 5 abstract methods
  public interface IPassengerServices
  {
    void checkIn(string bookingId);
    void getBoardingPass(string bookingId);
    void updatePassengerInfo(string passengerId, string newInfo);
    void getPassengerHistory(string passengerId);
    void requestRefund(string bookingId);
  }
}