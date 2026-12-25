using System.Data;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using HotelBooking.Interfaces;
using HotelBooking.Models;

namespace HotelBooking.Services;

public class RoomService : IRoomService
{
    private readonly List<Room> _rooms = new();
    public void AddRoom(Room room)
    {
        if (room == null)
        {
            Console.WriteLine("Room nullga teng!");
            return;
        }

        if (room.Id <= 0)
        {
            Console.WriteLine("Id musbat bulishi kerak!");
            return;
        }


        if (string.IsNullOrWhiteSpace(room.Number))
        {
            Console.WriteLine("Number bush yokida null bulmasligi kerak!");
            return;
        }

        room.Number = room.Number.Trim();

        bool existsId = _rooms.Exists(r => r.Id == room.Id);
        if (existsId)
        {
            Console.WriteLine("True: bunaqa idlik room allaqachon mavjud!");
            return;
        }

        bool numberExists = _rooms.Exists(r =>
           string.Equals(r.Number.Trim(), room.Number.Trim(), StringComparison.OrdinalIgnoreCase));

        if (numberExists)
        {
            Console.WriteLine("Bunaqa nomli xona allaqochon mavjud");
            return;
        }

        if (room.Capacity < 1 || room.Capacity > 10)
        {
            Console.WriteLine("Capacity 1 dan 10gacha bulishi kerak!");
            return;
        }

        if (string.IsNullOrWhiteSpace(room.Type))
        {
            Console.WriteLine("Type bush yokida null bulmasligi kerak!");
            return;
        }

        if (room.PricePerNight <= 0)
        {
            Console.WriteLine("Price musbat bulishi kerak!");
            return;
        }

        var newRoom = CopyRoom(room);
        _rooms.Add(newRoom);
        Console.WriteLine($"{newRoom.Number} xona ruyxatga quwildi!");
    }

    public Room GetRoomById(int id)
    {
        foreach (var room in _rooms)
        {
            if (room.Id == id)
            {
                var copyRoom = CopyRoom(room);
                return copyRoom;
            }
        }
        return null;
    }

    public void DeleteRoom(int id)
    {
        var room = GetRoomById(id);

        if (room == null)
        {
            Console.WriteLine($"Room topilmadi");
            return;
        }
        else 
        {
            int removed = _rooms.RemoveAll(r => r.Id == id);
            Console.WriteLine($"{room.Number} udalit qilindi!");
        }
    }

    public Room[] GetAllRooms()
    {
        List<Room> _copyRooms = new();
        foreach (var item in _rooms)
        {
            _copyRooms.Add(CopyRoom(item));
        }
        return _copyRooms.ToArray();
    }

    public void UpdateRoom(Room room)
    {
        if (room == null)
        {
            Console.WriteLine("Room null bulishi mumkin emas!");
            return;
        }

        if (string.IsNullOrWhiteSpace(room.Number))
        {
            Console.WriteLine("Number bush yokida null bulmasligi kerak!");
            return;
        }

        if (room.Id <= 0)
        {
            Console.WriteLine("Id musbat bulishi kerak!");
            return;
        }

        room.Number = room.Number.Trim();

        bool existsId = _rooms.Exists(r => r.Id == room.Id);
        if (!existsId)
        {
            Console.WriteLine("True: bunaqa idlik room mavjud emas!");
            return;
        }

        bool numberExists = _rooms.Exists(r =>
            r.Id != room.Id &&
            string.Equals(r.Number.Trim(), room.Number.Trim(), StringComparison.OrdinalIgnoreCase));

        if (numberExists)
        {
            Console.WriteLine("Bunaqa nomli xona allaqochon mavjud");
            return;
        }

        if (room.Capacity < 1 || room.Capacity > 10)
        {
            Console.WriteLine("Capacity 1 dan 10gacha bulishi kerak!");
            return;
        }

        if (string.IsNullOrWhiteSpace(room.Type))
        {
            Console.WriteLine("Type bush yokida null bulmasligi kerak!");
            return;
        }

        if (room.PricePerNight <= 0)
        {
            Console.WriteLine("Price musbat bulishi kerak!");
            return;
        }

        foreach (var r in _rooms)
        {
            if (r.Id == room.Id)
            {
                r.Number = room.Number;
                r.Type = room.Type;
                r.PricePerNight = room.PricePerNight;
                r.Capacity = room.Capacity;
            }
        }
    }

    private Room CopyRoom(Room room)
    {
        var newRoom = new Room()
        {
            Id = room.Id,
            Number = room.Number,
            Type = room.Type,
            PricePerNight = room.PricePerNight,
            Capacity = room.Capacity
        };

        return newRoom;
    }
}
