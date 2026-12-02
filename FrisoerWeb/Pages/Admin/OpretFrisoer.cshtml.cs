using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // User story 25: Som salonejer vil jeg gerne kunne oprette, ændre og slette frisører.
    // Denne side opretter en ny frisør. Kun admin kan bruge siden
    public class OpretFrisoerModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;
        private readonly PasswordHasher<LoginUser> _hasher = new PasswordHasher<LoginUser>();

        // Får repository fra Program.cs
        public OpretFrisoerModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Felterne i formularen
        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Ekspertise skal udfyldes")]
        public string Ekspertise { get; set; } = "";

        // E-mail og adgangskode skal bruges, når frisøren logger ind
        [BindProperty]
        [Required(ErrorMessage = "E-mail skal udfyldes")]
        [EmailAddress(ErrorMessage = "E-mailen har ikke et gyldigt format")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Adgangskode skal udfyldes")]
        [MinLength(8, ErrorMessage = "Adgangskoden skal være mindst 8 tegn")]
        public string Adgangskode { get; set; } = "";

        // Viser den tomme formular
        public IActionResult OnGet()
        {
            // Sender brugeren til login hvis det ikke er admin
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            return Page();
        }

        // Admin har trykket på Opret frisør
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            // To brugere må ikke have samme e-mail
            if (!string.IsNullOrWhiteSpace(Email) && _userRepository.EmailFindes(Email))
            {
                ModelState.AddModelError(nameof(Email), "E-mail er allerede i brug");
            }

            // Viser siden igen med fejlbeskeder hvis noget er forkert
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Laver frisøren med rollen Frisoer
            LoginUser frisoer = new LoginUser(
                _userRepository.NaesteId(),
                "",
                Navn.Trim(),
                Email.Trim(),
                "",
                "Frisoer",
                Ekspertise.Trim());

            // Giver adgang til frisørdelen, når frisøren logger ind
            frisoer.erFrisoer = true;

            // Adgangskoden gemmes som hash og aldrig som klar tekst
            frisoer.password = _hasher.HashPassword(frisoer, Adgangskode);

            _userRepository.Add(frisoer);

            // Sender admin til listen, hvor den nye frisør kan ses
            TempData["Besked"] = $"{frisoer.name} er oprettet.";
            return RedirectToPage("/Frisoerer");
        }
    }
}
