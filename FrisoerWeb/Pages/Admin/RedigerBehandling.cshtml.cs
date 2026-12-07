using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 23: Som salonejer vil jeg gerne kunne ændre en behandling, så hjemmesiden viser de rigtige priser.
    // Kun admin kan bruge siden
    public class RedigerBehandlingModel : MedarbejderPageModel
    {
        private readonly BehandlingRepository _behandlingRepository;

        // Får repository fra Program.cs
        public RedigerBehandlingModel(BehandlingRepository behandlingRepository)
        {
            _behandlingRepository = behandlingRepository;
        }

        // Id på den behandling der ændres, kommer fra linket
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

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

        // Viser formularen udfyldt med de nuværende værdier
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Finder behandlingen ud fra id
            Behandling? behandling = _behandlingRepository.GetById(Id);
            if (behandling == null)
            {
                return NotFound();
            }

            // Fylder felterne med de gamle værdier
            Navn = behandling.Navn;
            Pris = behandling.Pris;
            Varighed = behandling.Varighed;

            return Page();
        }

        // Admin har trykket på Gem ændringer
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Samme regler som når man opretter en behandling
            if (Pris <= 0)
            {
                ModelState.AddModelError(nameof(Pris), "Prisen skal være over 0");
            }

            if (Varighed <= 0)
            {
                ModelState.AddModelError(nameof(Varighed), "Varigheden skal være over 0 minutter");
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Laver behandlingen med det samme id men de nye værdier
            Behandling behandling = new Behandling(Id, Navn.Trim(), Pris!.Value, Varighed!.Value);

            // Update giver false hvis behandlingen ikke findes
            bool fundet = _behandlingRepository.Update(behandling);
            if (!fundet)
            {
                return NotFound();
            }

            // Sender admin til listen, hvor ændringen kan ses
            TempData["Besked"] = $"{behandling.Navn} er ændret.";
            return RedirectToPage("/Behandlinger");
        }
    }
}
