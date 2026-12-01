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

        public RedigerBookingModel(BookingRepository bookingRepository, UserRepository userRepository, BehandlingRepository behandlingRepository)
        {
            _bookingRepository = bookingRepository;
            _userRepository = userRepository;
            _behandlingRepository = behandlingRepository;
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

        // Den booking der ændres (kun sat ved ændring)
        public BookingVisning? Eksisterende { get; private set; }

        public bool ErAendring => Id != null;

        // Er alt valgt, så vi kan vise ledige tider?
        public bool AltValgt => KundeId != null && BehandlingId != null && FrisoerId != null && Dato != null;

        public DateOnly IDag => DateOnly.FromDateTime(DateTime.Now);

        public IActionResult OnGet()
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleAdmin);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
            }

            if (ErAendring)
            {
                Booking? booking = HentBooking();
                if (booking == null)
                {
                    return NotFound();
                }

                // Udfyld formularen med bookingens nuværende valg
                KundeId = booking.KundeId;
                BehandlingId ??= booking.BehandlingId;
                FrisoerId ??= booking.FrisoerId;
                Dato ??= booking.Dato;
                Tid ??= booking.StartTid;
            }

            IndlaesValg();
            return Page();
        }

        public IActionResult OnPost()
        {
            IActionResult? ingenAdgang = KontrollerAdgang(LoginModel.RolleAdmin);
            if (ingenAdgang != null)
            {
                return ingenAdgang;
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

            LoginUser? kunde = KundeId == null ? null : _userRepository.GetById(KundeId.Value);
            Behandling? behandling = BehandlingId == null ? null : _behandlingRepository.GetById(BehandlingId.Value);
            LoginUser? frisoer = FrisoerId == null ? null : _userRepository.GetFrisoer(FrisoerId.Value);

            if (kunde == null || kunde.rolle != LoginModel.RolleKunde) ModelState.AddModelError(nameof(KundeId), "Vælg en kunde");
            if (behandling == null) ModelState.AddModelError(nameof(BehandlingId), "Vælg en behandling");
            if (frisoer == null) ModelState.AddModelError(nameof(FrisoerId), "Vælg en frisør");
            if (Dato == null) ModelState.AddModelError(nameof(Dato), "Vælg en dato");
            if (Tid == null) ModelState.AddModelError(nameof(Tid), "Vælg en tid");

            if (!ModelState.IsValid)
            {
                IndlaesValg();
                return Page();
            }

            DateTime start = Tid!.Value;
            DateTime slut = start.AddMinutes(behandling!.Varighed);

            // Tiden skal være en af de ledige tider (åbningstid, fremtid og ikke optaget)
            List<DateTime> ledige = _bookingRepository.LedigeTider(frisoer!.userId, Dato!.Value, behandling.Varighed, DateTime.Now, Id ?? 0);
            bool ok = ledige.Contains(start);

            if (ok && ErAendring)
            {
                ok = _bookingRepository.Flyt(Id!.Value, frisoer.userId, behandling.BehandlingId, start, slut);
            }
            else if (ok)
            {
                ok = _bookingRepository.Book(kunde!.userId, frisoer.userId, behandling.BehandlingId, start, slut) != null;
            }

            if (!ok)
            {
                ModelState.AddModelError(nameof(Tid), "Tiden er optaget");
                Tid = null;
                IndlaesValg();
                return Page();
            }

            TempData["Besked"] = ErAendring
                ? $"Bookingen for {kunde!.name} er ændret."
                : $"Bookingen for {kunde!.name} er oprettet.";
            return RedirectToPage("/Admin/Bookinger");
        }

        // Henter den booking der ændres - null hvis den ikke findes eller er aflyst
        private Booking? HentBooking()
        {
            Booking? booking = _bookingRepository.GetById(Id!.Value);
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
            Kunder = _userRepository.GetByRolle(LoginModel.RolleKunde).OrderBy(k => k.name).ToList();
            Behandlinger = _behandlingRepository.GetAll();
            Frisoerer = _userRepository.GetByRolle("Frisoer");

            if (!AltValgt)
            {
                return;
            }

            Behandling? behandling = _behandlingRepository.GetById(BehandlingId!.Value);
            if (behandling == null || _userRepository.GetFrisoer(FrisoerId!.Value) == null)
            {
                return;
            }

            LedigeTider = _bookingRepository.LedigeTider(FrisoerId.Value, Dato!.Value, behandling.Varighed, DateTime.Now, Id ?? 0);
        }
    }
}
