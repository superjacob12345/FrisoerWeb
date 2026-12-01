using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // Administrationssiden - kun for brugere logget ind som admin
    public class AdminModel : MedarbejderPageModel
    {
        public IActionResult OnGet()
        {
            return KontrollerAdgang(LoginModel.RolleAdmin) ?? Page();
        }
    }
}
