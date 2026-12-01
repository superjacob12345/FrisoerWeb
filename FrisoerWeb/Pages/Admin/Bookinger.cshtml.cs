using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // US-18: Som salonejer vil jeg gerne se alle bookinger
    public class BookingerModel : MedarbejderPageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly UserRepository _userRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public BookingerModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
        }

        // Valgt frisør i filteret - null betyder alle frisører
        [BindProperty(SupportsGet = true)]
        public int? FrisoerId { get; set; }

        public List<LoginUser> Frisoerer { get; private set; } = new List<LoginUser>();
        public List<BookingVisning> Bookinger { get; private set; } = new List<BookingVisning>();

        public IActionResult OnGet()
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleAdmin);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            Frisoerer = _userRepository.GetByRolle("Frisoer");

            Bookinger = _bookingRepository
                .GetAlleAktive(FrisoerId)
                .Select(b => new BookingVisning(b, _userRepository, _behandlingRepository))
                .ToList();

            return Page();
        }
    }
}
