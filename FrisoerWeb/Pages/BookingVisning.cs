using KlasseLib;
using KlasseLib.Repositories;

namespace FrisoerWeb.Pages
{
    // En booking klar til at blive vist: med navn på kunde, frisør og behandling i stedet for id'er
    public class BookingVisning
    {
        public Booking Booking { get; }
        public string KundeNavn { get; }
        public string FrisoerNavn { get; }
        public string BehandlingNavn { get; }

        public BookingVisning(Booking booking, UserRepository users, BehandlingRepository behandlinger)
        {
            Booking = booking;

            // Finder kundens navn
            LoginUser? kunde = users.GetById(booking.KundeId);
            if (kunde == null)
            {
                KundeNavn = "Ukendt kunde";
            }
            else
            {
                KundeNavn = kunde.name;
            }

            // Finder frisørens navn
            LoginUser? frisoer = users.GetFrisoer(booking.FrisoerId);
            if (frisoer == null)
            {
                FrisoerNavn = "Ukendt frisør";
            }
            else
            {
                FrisoerNavn = frisoer.name;
            }

            // Finder behandlingens navn
            Behandling? behandling = behandlinger.GetById(booking.BehandlingId);
            if (behandling == null)
            {
                BehandlingNavn = "Ukendt behandling";
            }
            else
            {
                BehandlingNavn = behandling.Navn;
            }
        }
    }
}
