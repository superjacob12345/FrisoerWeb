using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle Booking-objekter (i hukommelsen).
    // Der findes kun én instans i hele appen, så alle kunder ser de samme bookinger.
    public class BookingRepository
    {
        // Salonens åbningstider og hvor tit der kan startes en ny tid
        public static readonly TimeOnly Aabner = new TimeOnly(9, 0);
        public static readonly TimeOnly Lukker = new TimeOnly(17, 0);
        public const int MinutterMellemTider = 30;

        private readonly List<Booking> _items = new List<Booking>();

        // Lås så to kunder ikke kan booke samme tid på præcis samme tidspunkt
        private readonly object _laas = new object();

        // Henter alle
        public List<Booking> GetAll()
        {
            lock (_laas)
            {
                return new List<Booking>(_items);
            }
        }

        // Finder én ud fra id - returnerer null hvis den ikke findes
        public Booking? GetById(int id)
        {
            lock (_laas)
            {
                return _items.Find(x => x.BookingId == id);
            }
        }

        // Henter en kundes kommende (ikke aflyste) bookinger, sorteret efter dato og tid
        public List<Booking> GetKommendeForKunde(int kundeId, DateTime nu)
        {
            lock (_laas)
            {
                return _items
                    .Where(x => x.KundeId == kundeId && x.ErAktiv && x.StartTid >= nu)
                    .OrderBy(x => x.StartTid)
                    .ToList();
            }
        }

        // Er salonen åben på denne dag? (lukket søndag)
        public static bool ErAabentDag(DateOnly dato)
        {
            return dato.DayOfWeek != DayOfWeek.Sunday;
        }

        // Tjekker om frisøren er ledig i hele perioden [start; slut[.
        // ignorerBookingId bruges når en booking ændres, så den ikke "optager" sin egen tid.
        public bool ErLedig(int frisoerId, DateTime start, DateTime slut, int? ignorerBookingId = null)
        {
            lock (_laas)
            {
                return ErLedigUdenLaas(frisoerId, start, slut, ignorerBookingId);
            }
        }

        // Finder alle ledige starttider hos en frisør på en dato for en behandling af en given varighed
        public List<DateTime> LedigeTider(int frisoerId, DateOnly dato, int varighedMinutter, DateTime nu, int? ignorerBookingId = null)
        {
            List<DateTime> tider = new List<DateTime>();
            if (!ErAabentDag(dato) || varighedMinutter <= 0)
            {
                return tider;
            }

            DateTime start = dato.ToDateTime(Aabner);
            DateTime lukketid = dato.ToDateTime(Lukker);

            lock (_laas)
            {
                while (start.AddMinutes(varighedMinutter) <= lukketid)
                {
                    DateTime slut = start.AddMinutes(varighedMinutter);
                    if (start > nu && ErLedigUdenLaas(frisoerId, start, slut, ignorerBookingId))
                    {
                        tider.Add(start);
                    }
                    start = start.AddMinutes(MinutterMellemTider);
                }
            }
            return tider;
        }

        // Opretter en booking hvis tiden er ledig - returnerer null hvis tiden allerede er taget
        public Booking? Book(int kundeId, int frisoerId, int behandlingId, DateTime start, DateTime slut)
        {
            lock (_laas)
            {
                if (!ErLedigUdenLaas(frisoerId, start, slut, null))
                {
                    return null;
                }
                int id = _items.Count == 0 ? 1 : _items.Max(x => x.BookingId) + 1;
                Booking booking = new Booking(id, kundeId, frisoerId, behandlingId, start, slut);
                _items.Add(booking);
                return booking;
            }
        }

        // Flytter en eksisterende booking hvis den nye tid er ledig - returnerer false hvis ikke
        public bool Flyt(int bookingId, int frisoerId, int behandlingId, DateTime start, DateTime slut)
        {
            lock (_laas)
            {
                Booking? booking = _items.Find(x => x.BookingId == bookingId);
                if (booking == null || !booking.ErAktiv || !ErLedigUdenLaas(frisoerId, start, slut, bookingId))
                {
                    return false;
                }
                booking.FrisoerId = frisoerId;
                booking.BehandlingId = behandlingId;
                booking.StartTid = start;
                booking.SlutTid = slut;
                booking.Dato = DateOnly.FromDateTime(start);
                return true;
            }
        }

        // Aflyser en booking - tiden bliver derefter ledig igen
        public bool Aflys(int bookingId)
        {
            lock (_laas)
            {
                Booking? booking = _items.Find(x => x.BookingId == bookingId);
                if (booking == null || !booking.ErAktiv)
                {
                    return false;
                }
                booking.Status = Booking.StatusAflyst;
                return true;
            }
        }

        // Tilføjer en ny - kaster fejl hvis id allerede findes
        public void Add(Booking item)
        {
            lock (_laas)
            {
                if (_items.Exists(x => x.BookingId == item.BookingId))
                {
                    throw new ArgumentException($"Der findes allerede en Booking med id {item.BookingId}");
                }
                _items.Add(item);
            }
        }

        // Opdaterer en eksisterende ud fra id - returnerer false hvis den ikke findes
        public bool Update(Booking item)
        {
            lock (_laas)
            {
                int index = _items.FindIndex(x => x.BookingId == item.BookingId);
                if (index == -1)
                {
                    return false;
                }
                _items[index] = item;
                return true;
            }
        }

        // Sletter ud fra id - returnerer false hvis den ikke findes
        public bool Delete(int id)
        {
            lock (_laas)
            {
                return _items.RemoveAll(x => x.BookingId == id) > 0;
            }
        }

        // To tider overlapper hvis den ene starter før den anden slutter og omvendt
        private bool ErLedigUdenLaas(int frisoerId, DateTime start, DateTime slut, int? ignorerBookingId)
        {
            return !_items.Exists(x =>
                x.FrisoerId == frisoerId &&
                x.ErAktiv &&
                x.BookingId != ignorerBookingId &&
                x.StartTid < slut &&
                start < x.SlutTid);
        }
    }
}
