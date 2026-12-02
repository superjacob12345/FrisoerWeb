using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FrisoerWeb.Pages;
using System.ComponentModel.DataAnnotations;

namespace FrisoerWeb.Pages.Admin
{
    public class AabningstiderModel : MedarbejderPageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "Du skal angive åbningstid")]
        public TimeSpan Aabner { get; set; }

        [BindProperty]
        [Required(ErrorMessage = "Du skal angive lukketid")]
        public TimeSpan Lukker { get; set; }

        public string Besked { get; set; } = "";

        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            Aabner = new TimeSpan(9, 0, 0);
            Lukker = new TimeSpan(17, 0, 0);

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            if (Lukker <= Aabner)
            {
                ModelState.AddModelError(
                    nameof(Lukker),
                    "Lukketiden skal være efter åbningstiden.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            Besked = "Åbningstiderne er gemt.";

            return Page();
        }
    }
}

