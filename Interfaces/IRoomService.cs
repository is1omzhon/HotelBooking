using HotelBooking.Models;

namespace HotelBooking.Interfaces;

public interface IRoomService
{
    void AddRoom(Room room);
    Room GetRoomById (int id);
    Room[] GetAllRooms();
    void UpdateRoom(Room room);
    void DeleteRoom(int id);

    void PrintUser();
}