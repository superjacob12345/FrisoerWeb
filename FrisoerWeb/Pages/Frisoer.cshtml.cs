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
            if (!HarAdgang(LoginModel.RolleFrisoer))
            {
                return SendTilLogin(LoginModel.RolleFrisoer);
            }

            // Id på frisøren der er logget ind (HarAdgang har tjekket at det findes)
            int id = (int)HttpContext.Session.GetInt32(LoginModel.SessionMedarbejderId);
            Frisoer = _userRepository.GetById(id);

            // Laver hver booking om til en BookingVisning med navne i stedet for id'er
            DagensBookinger = new List<BookingVisning>();
            foreach (Booking booking in _bookingRepository.GetForFrisoerPaaDag(id, IDag))
            {
                DagensBookinger.Add(new BookingVisning(booking, _userRepository, _behandlingRepository));
            }

            return Page();
        }
    }
}
