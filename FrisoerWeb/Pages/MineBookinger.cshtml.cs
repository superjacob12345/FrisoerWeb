using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-7: Som kunde vil jeg gerne se mine kommende bookinger
    public class MineBookingerModel : KundePageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly FrisoerRepository _frisoerRepository;
        private readonly BehandlingRepository _behandlingRepository;

        public MineBookingerModel(BookingRepository bookingRepository, FrisoerRepository frisoerRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _frisoerRepository = frisoerRepository;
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
            Bookinger = _bookingRepository
                .GetKommendeForKunde(KundeId.Value, DateTime.Now)
                .Select(b => new BookingVisning(b, _frisoerRepository, _behandlingRepository))
                .ToList();

            return Page();
        }
    }
}
