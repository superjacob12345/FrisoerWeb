using KlasseLib;
using KlasseLib.Repositories;

namespace FrisoerWeb.Pages
{
    // En booking klar til at blive vist: med navn på frisør og behandling i stedet for id'er
    public class BookingVisning
    {
        public Booking Booking { get; }
        public string FrisoerNavn { get; }
        public string BehandlingNavn { get; }

        public BookingVisning(Booking booking, FrisoerRepository frisoerer, BehandlingRepository behandlinger)
        {
            Booking = booking;
            FrisoerNavn = frisoerer.GetById(booking.FrisoerId)?.name ?? "Ukendt frisør";
            BehandlingNavn = behandlinger.GetById(booking.BehandlingId)?.Navn ?? "Ukendt behandling";
        }
    }
}
