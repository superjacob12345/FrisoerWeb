using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // Frisørsiden - kun for brugere logget ind som frisør
    // US-17: Som frisør vil jeg gerne se dagens bookinger
    public class FrisoerModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;
        private readonly BookingRepository _bookingRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public FrisoerModel(UserRepository userRepository, BookingRepository bookingRepository, BehandlingRepository behandlingRepository)
        {
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _behandlingRepository = behandlingRepository;
        }

        public LoginUser? Frisoer { get; private set; }

        public DateOnly IDag { get; } = DateOnly.FromDateTime(DateTime.Now);

        // Dagens bookinger hos frisøren, sorteret efter tid
        public List<BookingVisning> DagensBookinger { get; private set; } = new List<BookingVisning>();

        public IActionResult OnGet()
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleFrisoer);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            int id = HttpContext.Session.GetInt32(LoginModel.SessionMedarbejderId)!.Value;
            Frisoer = _userRepository.GetById(id);

            DagensBookinger = _bookingRepository
                .GetForFrisoerPaaDag(id, IDag)
                .Select(b => new BookingVisning(b, _userRepository, _behandlingRepository))
                .ToList();

            return Page();
        }
    }
}
