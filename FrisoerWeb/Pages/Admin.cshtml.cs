using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // Administrationssiden - kun for brugere logget ind som admin
    public class AdminModel : MedarbejderPageModel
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
