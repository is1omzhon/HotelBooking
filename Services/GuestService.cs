using System;
using HotelBooking.Interfaces;
using HotelBooking.Models;

public class GuestService : IGuestService
{
	private radonly List<Guest> _guests = new();


	public void AddGuest(Guest guest)
	{
		if (guest == null)
		{
			Console.WriteLine("Guest null");
			return;
		}

		if (guest.Id <= 0)
		{
			Console.WriteLine("Id musbat son bulishi kerak!");
			return;
		}

		bool existedId = _guests.Exists(r => r.Id == guest.Id);
		if (existedId)
		{
			Console.WriteLine("Bunaqa id lik Guest allaqachon mavjud!");
			return;
		}

		if (string.IsNullOrWhiteSpace(guest.FullName))
		{
			Console.WriteLine("FullName bush yokida null bulmasligi kerak!");
			return;
		}
        guest.FullName = guest.FullName.Trim();


        if (string.IsNullOrWhiteSpace(guest.Phone))
		{
			Console.WriteLine("Phone bush yokida null bulmasligi kerak!");
			return;
		}
        guest.Phone = guest.Phone.Trim();

		if (string.IsNullOrWhiteSpace(guest.Email))
        {
            Console.WriteLine("Email bush yokida null bulmasligi kerak!");
            return;
		}
        guest.Email = guest.Email.Trim();

        bool existsEmail = _guests.Exists(r => 
			string.Equals(r.Email.Trim(), guest.Email.Trim(), StringComparison.OrdinalIgnoreCase));
		if (existsEmail) 
		{
            Console.WriteLine("Bunaqa Guest Email allaqachon mavjud!");
            return;
        }

		var newGuest = CopyGuest(guest);
		_guests.Add(newGuest);
		Console.WriteLine($"{guest.FullName} ruyxatga qushildi!");
	}

	public Guest GetGuestById(int id)
	{
		foreach(var guest in _guests)
		{
			if(guest.Id == id)
			{
				var copyGuest = CopyGuest(guest);
				return copyGuest;
			}
		}
		return null;
	}

	public Guest[] GetAllGuests()
	{
		List<Guest> copyGuests = new();

		foreach (var guest in _guests)
		{
			copyGuests.Add(CopyGuest(guest));
		}
		return copyGuests.ToArray();
	}

	public void UpdateGuest(Guest guest)
	{
		if (guest == null)
		{
			Console.WriteLine("Guest null");
			return;
		}

		if (guest.Id <= 0)
		{
			Console.WriteLine("Id musbat son bulishi kerak!");
			return;
		}

		bool existedId = _guests.Exists(r => r.Id == guest.Id);
		if (!existedId)
		{
			Console.WriteLine("Bunaqa id lik guest mavjud emas!");
			return;
		}

		if (string.IsNullOrWhiteSpace(guest.FullName))
		{
			Console.WriteLine("FullName bush yokida null bulmasligi kerak!");
			return;
		}
		guest.FullName = guest.FullName.Trim();


		if (string.IsNullOrWhiteSpace(guest.Phone))
		{
			Console.WriteLine("Phone bush yokida null bulmasligi kerak!");
			return;
		}
		guest.Phone = guest.Phone.Trim();

		if (string.IsNullOrWhiteSpace(guest.Email))
		{
			Console.WriteLine("Email bush yokida null bulmasligi kerak!");
			return;
		}
		guest.Email = guest.Email.Trim();

		bool existsEmail = _guests.Exists(r => r.Id != guest.Id &&
			string.Equals(r.Email.Trim(), guest.Email.Trim(), StringComparison.OrdinalIgnoreCase));
		if (existsEmail)
		{
			Console.WriteLine("Bunaqa Guest Email allaqachon mavjud!");
			return;
		}

		foreach(var g in _guests)
		{
			if(g.Id == guest.Id)
			{
				g.FullName = guest.FullName;
				g.Phone = guest.Phone;
				g.Email = guest.Email;
			}
		}
	}

	public void DeleteGuest(int id)
	{
		var guest = GetGuestById(id);
		
		if(guest == null)
		{
			Console.WriteLine("Bunaq idlik guest mavjud emas!");
			return;
		}
		else
		{
            var deletedGuest = _guests.RemoveAll(g => g.Id == guest.Id);
			Console.WriteLine($"{guest.FullName} guest udalit qilindi!");
        }
	}

	private Guest CopyGuest(Guest guest)
	{
		var newGuest = new Guest()
		{
			Id = guest.Id,
			FullName = guest.FullName,
			Phone = guest.Phone,
			Email = guest.Email
		};

		return newGuest;
	}

}
