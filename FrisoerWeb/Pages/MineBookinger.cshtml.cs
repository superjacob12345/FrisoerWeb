using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-7: Som kunde vil jeg gerne se mine kommende bookinger
    public class MineBookingerModel : KundePageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly UserRepository _userRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public MineBookingerModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
        }

        public List<BookingVisning> Bookinger { get; private set; } = new List<BookingVisning>();

        public IActionResult OnGet()
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            // Kun kundens egne, kommende bookinger - sorteret efter dato og tid
            // Laver hver booking om til en BookingVisning med navne i stedet for id'er
            Bookinger = new List<BookingVisning>();
            foreach (Booking booking in _bookingRepository.GetKommendeForKunde(KundeId.Value, DateTime.Now))
            {
                Bookinger.Add(new BookingVisning(booking, _userRepository, _behandlingRepository));
            }

            return Page();
        }
    }
}
