using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-1: Som kunde vil jeg gerne oprette en bruger så jeg kan booke tider.
    public class OpretBrugerModel : PageModel
    {
        private readonly UserRepository _userRepository;
        private readonly PasswordHasher<LoginUser> _hasher = new PasswordHasher<LoginUser>();

        public OpretBrugerModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "E-mail skal udfyldes")]
        [EmailAddress(ErrorMessage = "E-mailen har ikke et gyldigt format")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Telefon skal udfyldes")]
        [Phone(ErrorMessage = "Telefonnummeret er ikke gyldigt")]
        public string Telefon { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Adgangskode skal udfyldes")]
        [MinLength(8, ErrorMessage = "Adgangskoden skal være mindst 8 tegn")]
        [DataType(DataType.Password)]
        public string Adgangskode { get; set; } = "";

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!string.IsNullOrWhiteSpace(Email) && _userRepository.EmailFindes(Email))
            {
                ModelState.AddModelError(nameof(Email), "E-mail er allerede i brug");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoginUser user = new LoginUser(
                _userRepository.NaesteId(),
                Telefon.Trim(),
                Navn.Trim(),
                Email.Trim(),
                "",       // adgangskode sættes lige nedenunder
                "Kunde",  // rolle
                "");      // kunder har ingen ekspertise

            // Adgangskoden gemmes som hash - aldrig i klar tekst
            user.password = _hasher.HashPassword(user, Adgangskode);

            _userRepository.Add(user);

            // Er det admin, der har oprettet kunden, vises kundelisten
            if (HttpContext.Session.GetString(LoginModel.SessionRolle) == LoginModel.RolleAdmin)
            {
                TempData["Besked"] = user.name + " er oprettet.";
                return RedirectToPage("/Admin/Kunder");
            }

            TempData["Besked"] = "Din bruger er oprettet. Du kan nu logge ind.";
            return RedirectToPage("/Login");
        }
    }
}
