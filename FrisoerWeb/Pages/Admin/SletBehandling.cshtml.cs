using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 24: Som salonejer vil jeg gerne kunne slette en behandling, så kunderne ikke længere kan booke den.
    // Siden spørger "Er du sikker?" før behandlingen slettes
    public class SletBehandlingModel : MedarbejderPageModel
    {
        private readonly BehandlingRepository _behandlingRepository;
        private readonly BookingRepository _bookingRepository;

        // Får repository fra Program.cs
        public SletBehandlingModel(BehandlingRepository behandlingRepository, BookingRepository bookingRepository)
        {
            _behandlingRepository = behandlingRepository;
            _bookingRepository = bookingRepository;
        }

        // Den behandling der skal slettes, så den kan vises på siden
        public Behandling? Behandling { get; private set; }

        // Er behandlingen brugt i en booking, kan den ikke slettes
        public bool HarBookinger { get; private set; }

        // Viser siden med "Er du sikker?"
        public IActionResult OnGet(int id)
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Finder behandlingen ud fra id
            Behandling = _behandlingRepository.GetById(id);
            if (Behandling == null)
            {
                return NotFound();
            }

            HarBookinger = _bookingRepository.BehandlingHarBookinger(id);
            return Page();
        }

        // Admin har trykket på Ja, slet
        public IActionResult OnPost(int id)
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Husker navnet så det kan vises i beskeden bagefter
            Behandling? behandling = _behandlingRepository.GetById(id);
            if (behandling == null)
            {
                return NotFound();
            }

            // Databasen tillader ikke, at man sletter en behandling med bookinger
            HarBookinger = _bookingRepository.BehandlingHarBookinger(id);
            if (HarBookinger)
            {
                Behandling = behandling;
                return Page();
            }

            _behandlingRepository.Delete(id);

            // Sender admin til listen, hvor behandlingen nu er væk
            TempData["Besked"] = $"{behandling.Navn} er slettet.";
            return RedirectToPage("/Behandlinger");
        }
    }
}
