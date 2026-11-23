using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle Booking-objekter (i hukommelsen)
    public class BookingRepository
    {
        private readonly List<Booking> _items = new List<Booking>();

        // Henter alle
        public List<Booking> GetAll()
        {
            return new List<Booking>(_items);
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public Booking? GetById(int id)
        {
            return _items.Find(x => x.BookingId == id);
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(Booking item)
        {
            if (GetById(item.BookingId) != null)
            {
                throw new ArgumentException($"Der findes allerede en Booking med id {item.BookingId}");
            }
            _items.Add(item);
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(Booking item)
        {
            int index = _items.FindIndex(x => x.BookingId == item.BookingId);
            if (index == -1)
            {
                return false;
            }
            _items[index] = item;
            return true;
        }

        // Sletter ud fra id - returnerer false hvis den ikke findes
        public bool Delete(int id)
        {
            return _items.RemoveAll(x => x.BookingId == id) > 0;
        }
    }
}

