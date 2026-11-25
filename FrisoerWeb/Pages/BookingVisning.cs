using KlasseLib;
using KlasseLib.Repositories;

namespace FrisoerWeb.Pages
{
    // Viser en booking med navne i stedet for id
    public class BookingVisning
    {
        // Selve bookingen
        public Booking Booking { get; }

        // Navn på frisøren
        public string FrisoerNavn { get; }

        // Navn på behandlingen
        public string BehandlingNavn { get; }

        // Finder navnene ud fra id i bookingen
        public BookingVisning(Booking booking, UserRepository frisoerer, BehandlingRepository behandlinger)
        {
            Booking = booking;

            // Finder frisøren, ellers Ukendt frisør
            FrisoerNavn = frisoerer.GetById(booking.FrisoerId)?.name ?? "Ukendt frisør";

            // Finder behandlingen, ellers Ukendt behandling
            BehandlingNavn = behandlinger.GetById(booking.BehandlingId)?.Navn ?? "Ukendt behandling";
        }
    }
}
