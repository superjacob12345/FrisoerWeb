using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // Admin kan ændre åbningstiderne for hver ugedag
    public class AabningstiderModel : MedarbejderPageModel
    {
        private readonly SalonRepository _salonRepository;

        public AabningstiderModel(SalonRepository salonRepository)
        {
            _salonRepository = salonRepository;
        }

        // En åbningstid for hver ugedag
        [BindProperty]
        public List<Aabningstid> Aabningstider { get; set; } = new List<Aabningstid>();

        public string Besked { get; set; } = "";

        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Aabningstider = _salonRepository.GetAabningstider();

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // Databasen kræver også gyldige tider på lukkede dage
            foreach (Aabningstid aabningstid in Aabningstider)
            {
                if (aabningstid.Lukker <= aabningstid.Aabner)
                {
                    ModelState.AddModelError(
                        string.Empty,
                        aabningstid.Dag + ": Lukketiden skal være efter åbningstiden.");
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Gemmer alle dagene i databasen
            foreach (Aabningstid aabningstid in Aabningstider)
            {
                _salonRepository.UpdateAabningstid(aabningstid);
            }

            Besked = "Åbningstiderne er gemt.";

            return Page();
        }
    }
}
