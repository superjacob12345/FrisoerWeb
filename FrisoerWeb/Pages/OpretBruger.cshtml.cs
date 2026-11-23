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
        private readonly KundeRepository _kundeRepository;
        private readonly PasswordHasher<LoginKunde> _hasher = new PasswordHasher<LoginKunde>();

        public OpretBrugerModel(KundeRepository kundeRepository)
        {
            _kundeRepository = kundeRepository;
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
            if (!string.IsNullOrWhiteSpace(Email) && _kundeRepository.EmailFindes(Email))
            {
                ModelState.AddModelError(nameof(Email), "E-mail er allerede i brug");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoginKunde kunde = new LoginKunde(
                _kundeRepository.NaesteId(),
                Telefon.Trim(),
                Navn.Trim(),
                Email.Trim(),
                "");

            // Adgangskoden gemmes som hash - aldrig i klar tekst
            kunde.password = _hasher.HashPassword(kunde, Adgangskode);

            _kundeRepository.Add(kunde);

            TempData["Besked"] = "Din bruger er oprettet. Du kan nu logge ind.";
            return RedirectToPage("/Login");
        }
    }
}
