using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-6: Som kunde vil jeg gerne kunne booke en behandling hos en frisør.
    // US-8: Samme side bruges til at ændre en booking (når AendrId er sat).
    public class BookingModel : KundePageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly UserRepository _userRepository;
        private readonly BehandlingRepository _behandlingRepository;
        private readonly SalonRepository _salonRepository;

        public BookingModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository, SalonRepository salonRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
            _salonRepository = salonRepository;
        }

        [BindProperty(SupportsGet = true)]
        public int? BehandlingId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? FrisoerId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateOnly? Dato { get; set; }

        // Id på den booking der ændres - null når der laves en ny booking
        [BindProperty(SupportsGet = true)]
        public int? AendrId { get; set; }

        // Den valgte starttid
        [BindProperty]
        public DateTime? Tid { get; set; }

        public List<Behandling> Behandlinger { get; private set; } = new List<Behandling>();
        public List<LoginUser> Frisoerer { get; private set; } = new List<LoginUser>();
        public List<DateTime> LedigeTider { get; private set; } = new List<DateTime>();

        // Bruges til at vise åbningstiderne, når der ikke er ledige tider
        public Salon Salon { get; private set; } = new Salon("", "");

        // Den booking der ændres (kun sat i ændre-tilstand)
        public Booking? Eksisterende { get; private set; }

        public bool ErAendring
        {
            get { return AendrId != null; }
        }

        // Er behandling, frisør og dato valgt, så vi kan vise tider?
        public bool AltValgt
        {
            get { return BehandlingId != null && FrisoerId != null && Dato != null; }
        }

        public DateOnly IDag
        {
            get { return DateOnly.FromDateTime(DateTime.Now); }
        }

        public IActionResult OnGet()
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            if (ErAendring)
            {
                Eksisterende = HentEgenBooking();
                if (Eksisterende == null)
                {
                    return NotFound();
                }

                // Udfyld formularen med bookingens nuværende valg (hvis kunden ikke har valgt noget nyt)
                if (BehandlingId == null)
                {
                    BehandlingId = Eksisterende.BehandlingId;
                }
                if (FrisoerId == null)
                {
                    FrisoerId = Eksisterende.FrisoerId;
                }
                if (Dato == null)
                {
                    Dato = Eksisterende.Dato;
                }
            }

            IndlaesValg();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (KundeId == null)
            {
                return TilLogin();
            }

            if (ErAendring)
            {
                Eksisterende = HentEgenBooking();
                if (Eksisterende == null)
                {
                    return NotFound();
                }
            }

            // Henter det valgte fra repositories
            Behandling? behandling = null;
            if (BehandlingId != null)
            {
                behandling = _behandlingRepository.GetById(BehandlingId.Value);
            }

            LoginUser? frisoer = null;
            if (FrisoerId != null)
            {
                frisoer = _userRepository.GetFrisoer(FrisoerId.Value);
            }

            // Tjekker at alt er valgt
            if (behandling == null)
            {
                ModelState.AddModelError(nameof(BehandlingId), "Vælg en behandling");
            }
            if (frisoer == null)
            {
                ModelState.AddModelError(nameof(FrisoerId), "Vælg en frisør");
            }
            if (Dato == null)
            {
                ModelState.AddModelError(nameof(Dato), "Vælg en dato");
            }
            if (Tid == null)
            {
                ModelState.AddModelError(nameof(Tid), "Vælg en tid");
            }

            if (!ModelState.IsValid || behandling == null || frisoer == null || Dato == null || Tid == null)
            {
                IndlaesValg();
                return Page();
            }

            DateTime start = Tid.Value;
            DateTime slut = start.AddMinutes(behandling.Varighed);

            // Tiden skal være en af de ledige tider på den valgte dag (åbningstid, fremtid og ikke booket)
            List<DateTime> ledige = _bookingRepository.LedigeTider(frisoer.userId, Dato.Value, behandling.Varighed, DateTime.Now, IgnorerId());
            bool ok = ledige.Contains(start);

            int bookingId = 0;
            if (ok && AendrId != null)
            {
                // US-13: Flytter den eksisterende booking
                ok = _bookingRepository.Flyt(AendrId.Value, frisoer.userId, behandling.BehandlingId, start, slut);
                bookingId = AendrId.Value;
            }
            else if (ok)
            {
                // US-10: Opretter en ny booking
                Booking? ny = _bookingRepository.Book(KundeId.Value, frisoer.userId, behandling.BehandlingId, start, slut);
                if (ny == null)
                {
                    ok = false;
                }
                else
                {
                    bookingId = ny.BookingId;
                }
            }

            if (!ok)
            {
                ModelState.AddModelError(nameof(Tid), "Tiden er optaget");
                IndlaesValg();
                return Page();
            }

            TempData["Besked"] = ErAendring ? "Din booking er ændret." : "Din tid er booket.";
            return RedirectToPage("/Bekraeftelse", new { id = bookingId });
        }

        // Henter bookingen der skal ændres - men kun hvis den tilhører kunden og ikke er aflyst
        private Booking? HentEgenBooking()
        {
            if (AendrId == null)
            {
                return null;
            }

            Booking? booking = _bookingRepository.GetById(AendrId.Value);
            if (booking == null || booking.KundeId != KundeId || !booking.ErAktiv)
            {
                return null;
            }
            return booking;
        }

        // Fylder dropdowns og ledige tider ud
        private void IndlaesValg()
        {
            Behandlinger = _behandlingRepository.GetAll();
            Frisoerer = _userRepository.GetByRolle("Frisoer");
            Salon = _salonRepository.GetSalon();

            // Tider kan først vises, når behandling, frisør og dato er valgt
            if (BehandlingId == null || FrisoerId == null || Dato == null)
            {
                return;
            }

            Behandling? behandling = _behandlingRepository.GetById(BehandlingId.Value);
            if (behandling == null || _userRepository.GetFrisoer(FrisoerId.Value) == null)
            {
                return;
            }

            // US-9: Henter ledige tider til siden
            LedigeTider = _bookingRepository.LedigeTider(FrisoerId.Value, Dato.Value, behandling.Varighed, DateTime.Now, IgnorerId());
        }

        // US-9: Id på bookingen der ændres, 0 hvis det er en ny booking
        private int IgnorerId()
        {
            if (AendrId == null)
            {
                return 0;
            }
            return AendrId.Value;
        }
    }
}
