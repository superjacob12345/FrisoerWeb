
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // Fælles kontrol til alle sider, der kræver administratoradgang
    public abstract class AdminPageModel : PageModel
    {
        protected IActionResult KontrollerAdminAdgang()
        {
            // Er der ingen medarbejder logget ind?
            if (HttpContext.Session.GetInt32(
                LoginModel.SessionMedarbejderId) == null)
            {
                return RedirectToPage("/Login");
            }

            // Er den loggede medarbejder administrator?
            if (HttpContext.Session.GetString(
                LoginModel.SessionErAdmin) != "true")
            {
                return new StatusCodeResult(403);
            }

            return Page();
        }
    }
}
