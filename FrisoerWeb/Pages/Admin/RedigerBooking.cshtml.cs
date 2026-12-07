using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // US-19: Som salonejer vil jeg gerne kunne oprette en booking for en kunde
    // US-20: Som salonejer vil jeg gerne kunne ændre en booking (når Id er sat)
    public class RedigerBookingModel : MedarbejderPageModel
    {
        private readonly BookingRepository _bookingRepository;
        private readonly UserRepository _userRepository;
        private readonly BehandlingRepository _behandlingRepository;
        private readonly SalonRepository _salonRepository;

        public RedigerBookingModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository, SalonRepository salonRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
            _salonRepository = salonRepository;
        }

        // Id på den booking der ændres - null når der oprettes en ny booking
        [BindProperty(SupportsGet = true)]
        public int? Id { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? KundeId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? BehandlingId { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? FrisoerId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateOnly? Dato { get; set; }

        // Den valgte starttid
        [BindProperty]
        public DateTime? Tid { get; set; }

        public List<LoginUser> Kunder { get; private set; } = new List<LoginUser>();
        public List<Behandling> Behandlinger { get; private set; } = new List<Behandling>();
        public List<LoginUser> Frisoerer { get; private set; } = new List<LoginUser>();
        public List<DateTime> LedigeTider { get; private set; } = new List<DateTime>();

        // Bruges til at vise åbningstiderne, når der ikke er ledige tider
        public Salon Salon { get; private set; } = new Salon("", "");

        // Den booking der ændres (kun sat ved ændring)
        public BookingVisning? Eksisterende { get; private set; }

        // Ændrer vi en booking? (ellers opretter vi en ny)
        public bool ErAendring
        {
            get { return Id != null; }
        }

        // Er alt valgt, så vi kan vise ledige tider?
        public bool AltValgt
        {
            get { return KundeId != null && BehandlingId != null && FrisoerId != null && Dato != null; }
        }

        public DateOnly IDag
        {
            get { return DateOnly.FromDateTime(DateTime.Now); }
        }

        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            if (ErAendring)
            {
                Booking? booking = HentBooking();
                if (booking == null)
                {
                    return NotFound();
                }

                // Udfylder formularen med bookingens nuværende valg (hvis admin ikke har valgt noget nyt)
                KundeId = booking.KundeId;
                if (BehandlingId == null)
                {
                    BehandlingId = booking.BehandlingId;
                }
                if (FrisoerId == null)
                {
                    FrisoerId = booking.FrisoerId;
                }
                if (Dato == null)
                {
                    Dato = booking.Dato;
                }
                if (Tid == null)
                {
                    Tid = booking.StartTid;
                }
            }

            IndlaesValg();
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            if (ErAendring)
            {
                Booking? booking = HentBooking();
                if (booking == null)
                {
                    return NotFound();
                }

                // Kunden kan ikke skiftes på en eksisterende booking
                KundeId = booking.KundeId;
            }

            // Henter det valgte fra repositories
            LoginUser? kunde = null;
            if (KundeId != null)
            {
                kunde = _userRepository.GetById(KundeId.Value);
            }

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
            if (kunde == null || kunde.rolle != LoginModel.RolleKunde)
            {
                ModelState.AddModelError(nameof(KundeId), "Vælg en kunde");
            }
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

            if (!ModelState.IsValid || kunde == null || behandling == null || frisoer == null || Dato == null || Tid == null)
            {
                IndlaesValg();
                return Page();
            }

            DateTime start = Tid.Value;
            DateTime slut = start.AddMinutes(behandling.Varighed);

            // Tiden skal være en af de ledige tider (åbningstid, fremtid og ikke optaget)
            List<DateTime> ledige = _bookingRepository.LedigeTider(frisoer.userId, Dato.Value, behandling.Varighed, DateTime.Now, IgnorerId());
            bool ok = ledige.Contains(start);

            if (ok && Id != null)
            {
                // US-20: Flytter den eksisterende booking
                ok = _bookingRepository.Flyt(Id.Value, frisoer.userId, behandling.BehandlingId, start, slut);
            }
            else if (ok)
            {
                // US-19: Opretter en ny booking
                Booking? ny = _bookingRepository.Book(kunde.userId, frisoer.userId, behandling.BehandlingId, start, slut);
                ok = ny != null;
            }

            if (!ok)
            {
                ModelState.AddModelError(nameof(Tid), "Tiden er optaget");
                Tid = null;
                IndlaesValg();
                return Page();
            }

            if (ErAendring)
            {
                TempData["Besked"] = "Bookingen for " + kunde.name + " er ændret.";
            }
            else
            {
                TempData["Besked"] = "Bookingen for " + kunde.name + " er oprettet.";
            }
            return RedirectToPage("/Admin/Bookinger");
        }

        // Henter den booking der ændres - null hvis den ikke findes eller er aflyst
        private Booking? HentBooking()
        {
            if (Id == null)
            {
                return null;
            }

            Booking? booking = _bookingRepository.GetById(Id.Value);
            if (booking == null || !booking.ErAktiv)
            {
                return null;
            }
            Eksisterende = new BookingVisning(booking, _userRepository, _behandlingRepository);
            return booking;
        }

        // Fylder dropdowns og ledige tider ud
        private void IndlaesValg()
        {
            Kunder = _userRepository.GetByRolle(LoginModel.RolleKunde);
            Behandlinger = _behandlingRepository.GetAll();
            Frisoerer = _userRepository.GetByRolle("Frisoer");
            Salon = _salonRepository.GetSalon();

            // Tider kan først vises, når kunde, behandling, frisør og dato er valgt
            if (KundeId == null || BehandlingId == null || FrisoerId == null || Dato == null)
            {
                return;
            }

            Behandling? behandling = _behandlingRepository.GetById(BehandlingId.Value);
            LoginUser? frisoer = _userRepository.GetFrisoer(FrisoerId.Value);
            if (behandling == null || frisoer == null)
            {
                return;
            }

            LedigeTider = _bookingRepository.LedigeTider(frisoer.userId, Dato.Value, behandling.Varighed, DateTime.Now, IgnorerId());
        }

        // Id på bookingen der ændres, 0 hvis det er en ny booking
        private int IgnorerId()
        {
            if (Id == null)
            {
                return 0;
            }
            return Id.Value;
        }
    }
}
