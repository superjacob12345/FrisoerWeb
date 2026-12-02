using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // Fælles basisklasse for sider der kræver at kunden er logget ind
    public abstract class KundePageModel : PageModel
    {
        // Id på den kunde der er logget ind - null hvis ingen er logget ind
        protected int? KundeId
        {
            get { return HttpContext.Session.GetInt32(LoginModel.SessionKundeId); }
        }

        // Sender brugeren til login-siden
        protected IActionResult TilLogin()
        {
            return RedirectToPage("/Login");
        }
    }
}
