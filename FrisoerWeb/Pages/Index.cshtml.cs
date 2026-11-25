using KlasseLib;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-8: Forsiden viser salonens informationer - kræver ikke login
    public class IndexModel : PageModel
    {
        private readonly Salon _salon;

        public IndexModel(Salon salon)
        {
            _salon = salon;
        }

        public Salon Salon
        {
            get { return _salon; }
        }

        public void OnGet()
        {

        }
    }
}
