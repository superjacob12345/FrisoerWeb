using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 22: Som salonejer vil jeg gerne kunne oprette en behandling, så kunderne kan booke den.
    // Kun admin kan bruge siden
    public class OpretBehandlingModel : MedarbejderPageModel
    {
        private readonly BehandlingRepository _behandlingRepository;

        // Får repository fra Program.cs
        public OpretBehandlingModel(BehandlingRepository behandlingRepository)
        {
            _behandlingRepository = behandlingRepository;
        }

        // Felterne i formularen
        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        [StringLength(100, ErrorMessage = "Navn må højst være 100 tegn")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Pris skal udfyldes")]
        public decimal? Pris { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Varighed skal udfyldes")]
        public int? Varighed { get; set; }

        // Viser den tomme formular
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            return Page();
        }

        // Admin har trykket på Opret behandling
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Prisen skal være over 0
            if (Pris <= 0)
            {
                ModelState.AddModelError(nameof(Pris), "Prisen skal være over 0");
            }

            // Varigheden skal være over 0
            if (Varighed <= 0)
            {
                ModelState.AddModelError(nameof(Varighed), "Varigheden skal være over 0 minutter");
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Laver den nye behandling med det næste ledige id
            // Felterne er tjekket ovenfor, så de har en værdi her
            Behandling behandling = new Behandling(
                _behandlingRepository.NaesteId(),
                Navn.Trim(),
                Pris!.Value,
                Varighed!.Value);

            _behandlingRepository.Add(behandling);

            // Sender admin til listen med behandlinger, hvor den nye kan ses
            TempData["Besked"] = $"{behandling.Navn} er oprettet.";
            return RedirectToPage("/Behandlinger");
        }
    }
}
