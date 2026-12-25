using HotelBooking.Models;

namespace HotelBooking.Interfaces;

public interface IGuestService
{
    void AddGuest(Guest guest);
    Guest GetGuestById(int id);
    Guest[] GetAllGuests();
    void UpdateGuest(Guest guest);
    void DeleteGuest(int id);
}