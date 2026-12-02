using System;

namespace KlasseLib.Repositories
{
    // Repository der holder styr på alle Booking-objekter (i hukommelsen).
    // Der findes kun én instans i hele appen, så alle kunder ser de samme bookinger.
    public class BookingRepository
    {
        private readonly List<Booking> _items = new List<Booking>();

        // Lås så to kunder ikke kan booke samme tid på præcis samme tidspunkt
        private readonly object _laas = new object();

        // Opretter repositoriet med testbookinger i dag og i morgen,
        // så frisør- og adminsiderne har noget at vise
        public BookingRepository()
        {
            DateTime iDag = DateTime.Today;

            // Kunde 4 (Karen) hos Dorthe (1), Mikkel (2) og Maaz (3)
            Book(4, 1, 2, iDag.AddHours(10), iDag.AddHours(11));
            Book(4, 1, 4, iDag.AddHours(13), iDag.AddHours(14).AddMinutes(30));
            Book(4, 2, 1, iDag.AddHours(9), iDag.AddHours(9).AddMinutes(30));
            Book(4, 3, 3, iDag.AddDays(1).AddHours(11), iDag.AddDays(1).AddHours(11).AddMinutes(30));
        }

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
                List<Booking> resultat = new List<Booking>();
                foreach (Booking booking in _items)
                {
                    if (booking.KundeId == kundeId && booking.ErAktiv && booking.StartTid >= nu)
                    {
                        resultat.Add(booking);
                    }
                }

                // Sorterer efter starttid (se CompareTo i Booking)
                resultat.Sort();
                return resultat;
            }
        }

        // US-17: Henter en frisørs (ikke aflyste) bookinger på en bestemt dag, sorteret efter tid
        public List<Booking> GetForFrisoerPaaDag(int frisoerId, DateOnly dato)
        {
            lock (_laas)
            {
                List<Booking> resultat = new List<Booking>();
                foreach (Booking booking in _items)
                {
                    if (booking.FrisoerId == frisoerId && booking.ErAktiv && booking.Dato == dato)
                    {
                        resultat.Add(booking);
                    }
                }

                // Sorterer efter starttid (se CompareTo i Booking)
                resultat.Sort();
                return resultat;
            }
        }

        // US-18: Henter alle (ikke aflyste) bookinger sorteret efter dato og tid.
        // Er frisoerId sat, hentes kun den frisørs bookinger.
        public List<Booking> GetAlleAktive(int? frisoerId)
        {
            lock (_laas)
            {
                List<Booking> resultat = new List<Booking>();
                foreach (Booking booking in _items)
                {
                    if (!booking.ErAktiv)
                    {
                        continue;
                    }

                    // Ingen frisør valgt = alle frisører
                    if (frisoerId == null || booking.FrisoerId == frisoerId)
                    {
                        resultat.Add(booking);
                    }
                }

                // Sorterer efter starttid (se CompareTo i Booking)
                resultat.Sort();
                return resultat;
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

        // US-9: Finder ledige tider hver hele time fra kl. 9 til 16
        // ignorerBookingId er 0 ved en ny booking
        public List<DateTime> LedigeTider(int frisoerId, DateOnly dato, int varighedMinutter, DateTime nu, int ignorerBookingId)
        {
            List<DateTime> tider = new List<DateTime>();

            // Lukket om søndagen
            if (!ErAabentDag(dato))
            {
                return tider;
            }

            // Salonen lukker kl. 17
            DateTime lukketid = dato.ToDateTime(new TimeOnly(17, 0));

            // Går igennem hver hele time fra kl. 9 til 16
            for (int time = 9; time <= 16; time++)
            {
                DateTime start = dato.ToDateTime(new TimeOnly(time, 0));
                DateTime slut = start.AddMinutes(varighedMinutter);

                // Tiden skal ligge efter nu
                bool erIFremtiden = start > nu;

                // Behandlingen skal være færdig før lukketid
                bool naarAtBliveFaerdig = slut <= lukketid;

                // Frisøren må ikke have en booking på det tidspunkt
                bool erLedig = ErLedig(frisoerId, start, slut, ignorerBookingId);

                // Tilføjer tiden hvis alt passer
                if (erIFremtiden && naarAtBliveFaerdig && erLedig)
                {
                    tider.Add(start);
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
                // Finder det næste ledige id (største id + 1)
                int id = 1;
                foreach (Booking b in _items)
                {
                    if (b.BookingId >= id)
                    {
                        id = b.BookingId + 1;
                    }
                }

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
