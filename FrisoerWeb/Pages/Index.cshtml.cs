using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-8: Forsiden viser salonens informationer - kræver ikke login
    public class IndexModel : PageModel
    {
        private readonly SalonRepository _salonRepository;

        public IndexModel(SalonRepository salonRepository)
        {
            _salonRepository = salonRepository;
        }

        public Salon Salon { get; private set; } = new Salon("", "");

        // Henter salonens oplysninger fra databasen
        public void OnGet()
        {
            Salon = _salonRepository.GetSalon();
        }
    }
}
