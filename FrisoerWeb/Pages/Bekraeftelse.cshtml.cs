using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-6: Efter booking vises en bekræftelse med dato, tid, frisør og behandling
    public class BekraeftelseModel : KundePageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly FrisoerRepository _frisoerRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public BekraeftelseModel(BookingRepository bookingRepository, FrisoerRepository frisoerRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _frisoerRepository = frisoerRepository;
            _behandlingRepository = behandlingRepository;
        }

        public BookingVisning? Visning { get; private set; }

        public IActionResult OnGet(int id)
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            // Kunden må kun se sine egne bookinger
            Booking? booking = _bookingRepository.GetById(id);
            if (booking == null || booking.KundeId != KundeId || !booking.ErAktiv)
            {
                return NotFound();
            }

            Visning = new BookingVisning(booking, _frisoerRepository, _behandlingRepository);
            return Page();
        }
    }
}
