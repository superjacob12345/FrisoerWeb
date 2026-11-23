using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-8: Kunden skal bekræfte, før en booking aflyses. En aflyst tid bliver ledig igen.
    public class AflysBookingModel : KundePageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly FrisoerRepository _frisoerRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public AflysBookingModel(BookingRepository bookingRepository, FrisoerRepository frisoerRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _frisoerRepository = frisoerRepository;
            _behandlingRepository = behandlingRepository;
        }

        public BookingVisning? Visning { get; private set; }

        // Viser "Er du sikker?"-siden
        public IActionResult OnGet(int id)
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            Booking? booking = HentEgenBooking(id);
            if (booking == null)
            {
                return NotFound();
            }

            Visning = new BookingVisning(booking, _frisoerRepository, _behandlingRepository);
            return Page();
        }

        // Kunden har trykket "Ja, aflys"
        public IActionResult OnPost(int id)
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            if (HentEgenBooking(id) == null || !_bookingRepository.Aflys(id))
            {
                return NotFound();
            }

            TempData["Besked"] = "Din booking er aflyst.";
            return RedirectToPage("/MineBookinger");
        }

        // Kunden må kun aflyse sine egne bookinger
        private Booking? HentEgenBooking(int id)
        {
            Booking? booking = _bookingRepository.GetById(id);
            if (booking == null || booking.KundeId != KundeId || !booking.ErAktiv)
            {
                return null;
            }
            return booking;
        }
    }
}
