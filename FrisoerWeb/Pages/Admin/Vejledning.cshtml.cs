using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // Kort vejledning til admin
    public class VejledningModel : MedarbejderPageModel
    {
        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            return Page();
        }
    }
}
