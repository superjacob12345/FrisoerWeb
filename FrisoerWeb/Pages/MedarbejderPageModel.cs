using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // Fælles basisklasse for sider der kun må ses af en bestemt medarbejderrolle
    public abstract class MedarbejderPageModel : PageModel
    {
        // Navnet på den medarbejder der er logget ind
        public string MedarbejderNavn
        {
            get
            {
                string? navn = HttpContext.Session.GetString(LoginModel.SessionMedarbejderNavn);
                if (navn == null)
                {
                    return "";
                }
                return navn;
            }
        }

        // Tjekker om brugeren er logget ind med den rigtige rolle
        protected bool HarAdgang(string rolle)
        {
            bool loggetInd = HttpContext.Session.GetInt32(LoginModel.SessionMedarbejderId) != null;
            bool rigtigRolle = HttpContext.Session.GetString(LoginModel.SessionRolle) == rolle;

            return loggetInd && rigtigRolle;
        }

        // Sender brugeren til login med rollen valgt på forhånd
        protected IActionResult SendTilLogin(string rolle)
        {
            return RedirectToPage("/Login", new { loginSom = rolle });
        }
    }
}
