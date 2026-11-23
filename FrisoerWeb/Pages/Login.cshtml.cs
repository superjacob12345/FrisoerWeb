using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    // US-2: Som kunde vil jeg gerne kunne logge ind, så jeg kan se mine bookinger.
    public class LoginModel : PageModel
    {
        public const string SessionKundeId = "KundeId";
        public const string SessionKundeNavn = "KundeNavn";

        private readonly KundeRepository _kundeRepository;
        private readonly PasswordHasher<LoginKunde> _hasher = new PasswordHasher<LoginKunde>();

        public LoginModel(KundeRepository kundeRepository)
        {
            _kundeRepository = kundeRepository;
        }

        [BindProperty]
        [Required(ErrorMessage = "E-mail skal udfyldes")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Adgangskode skal udfyldes")]
        [DataType(DataType.Password)]
        public string Adgangskode { get; set; } = "";

        // Siden kunden skal sendes tilbage til efter login (fx /Booking)
        [BindProperty(SupportsGet = true)]
        public string? ReturnUrl { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoginKunde? kunde = _kundeRepository.GetByEmail(Email);

            bool korrekt = kunde != null &&
                _hasher.VerifyHashedPassword(kunde, kunde.password, Adgangskode) != PasswordVerificationResult.Failed;

            if (!korrekt)
            {
                // Samme fejl uanset om det er e-mail eller adgangskode der er forkert
                ModelState.AddModelError(string.Empty, "Forkert e-mail eller adgangskode");
                return Page();
            }

            HttpContext.Session.SetInt32(SessionKundeId, kunde!.kundeId);
            HttpContext.Session.SetString(SessionKundeNavn, kunde.name);

            // Kun lokale adresser, så login ikke kan bruges til at sende folk videre til fremmede sider
            if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
            {
                return LocalRedirect(ReturnUrl);
            }
            return RedirectToPage("/Index");
        }

        // Log ud: rydder sessionen så brugeren ikke længere er logget ind
        public IActionResult OnPostLogud()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
