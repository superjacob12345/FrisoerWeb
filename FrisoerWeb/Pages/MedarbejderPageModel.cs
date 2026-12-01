using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // Fælles basisklasse for sider der kun må ses af en bestemt medarbejderrolle
    public abstract class MedarbejderPageModel : PageModel
    {
        // Navnet på den medarbejder der er logget ind
        public string MedarbejderNavn =>
            HttpContext.Session.GetString(LoginModel.SessionMedarbejderNavn) ?? "";

        // Giver null hvis brugeren er logget ind med den rigtige rolle,
        // ellers sendes brugeren til login med rollen valgt på forhånd
        protected IActionResult? KontrollerAdgang(string rolle)
        {
            bool loggetInd = HttpContext.Session.GetInt32(LoginModel.SessionMedarbejderId) != null;
            bool rigtigRolle = HttpContext.Session.GetString(LoginModel.SessionRolle) == rolle;

            if (loggetInd && rigtigRolle)
            {
                return null;
            }

            return RedirectToPage("/Login", new { loginSom = rolle, returnUrl = (string?)null });
        }
    }
}
