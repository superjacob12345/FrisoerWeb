using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages
{
    // US-4: Som kunde vil jeg gerne kunne ændre mit navn og telefonnummer
    public class MinProfilModel : KundePageModel
    {
        private readonly UserRepository _userRepository;

        public MinProfilModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [BindProperty]
        [Required(ErrorMessage = "Navn må ikke være tomt")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Telefon må ikke være tomt")]
        [Phone(ErrorMessage = "Telefonnummeret er ikke gyldigt")]
        public string Telefon { get; set; } = "";

        // E-mail vises kun - den kan ikke ændres her
        public string Email { get; private set; } = "";

        public IActionResult OnGet()
        {
            LoginUser? user = HentBruger();
            if (user == null)
            {
                return TilLogin();
            }

            Navn = user.name;
            Telefon = user.phoneNumber;
            Email = user.email;
            return Page();
        }

        public IActionResult OnPost()
        {
            LoginUser? user = HentBruger();
            if (user == null)
            {
                return TilLogin();
            }

            Email = user.email;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            user.name = Navn.Trim();
            user.phoneNumber = Telefon.Trim();
            _userRepository.Update(user);

            // Navnet i menulinjen skal også vise det nye navn
            HttpContext.Session.SetString(LoginModel.SessionKundeNavn, user.name);

            TempData["Besked"] = "Dine oplysninger er gemt.";
            return RedirectToPage();
        }

        // Henter den bruger der er logget ind - null hvis ingen er logget ind
        private LoginUser? HentBruger()
        {
            return KundeId == null ? null : _userRepository.GetById(KundeId.Value);
        }
    }
}
