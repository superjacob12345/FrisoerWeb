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
            KundeNavn = users.GetById(booking.KundeId)?.name ?? "Ukendt kunde";
            FrisoerNavn = users.GetFrisoer(booking.FrisoerId)?.name ?? "Ukendt frisør";
            BehandlingNavn = behandlinger.GetById(booking.BehandlingId)?.Navn ?? "Ukendt behandling";
        }
    }
}
