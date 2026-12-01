using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // US-21: Som salonejer vil jeg gerne kunne slette en booking, hvis kunden aflyser.
    // Siden spørger "Er du sikker?" før bookingen slettes, og tiden bliver ledig igen.
    public class SletBookingModel : MedarbejderPageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly UserRepository _userRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public SletBookingModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
        }

        public BookingVisning? Visning { get; private set; }

        // Viser "Er du sikker?"-siden
        public IActionResult OnGet(int id)
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleAdmin);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            Booking? booking = _bookingRepository.GetById(id);
            if (booking == null)
            {
                return NotFound();
            }

            Visning = new BookingVisning(booking, _userRepository, _behandlingRepository);
            return Page();
        }

        // Admin har trykket "Ja, slet"
        public IActionResult OnPost(int id)
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleAdmin);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            if (!_bookingRepository.Delete(id))
            {
                return NotFound();
            }

            TempData["Besked"] = "Bookingen er slettet, og tiden er ledig igen.";
            return RedirectToPage("/Admin/Bookinger");
        }
    }
}
