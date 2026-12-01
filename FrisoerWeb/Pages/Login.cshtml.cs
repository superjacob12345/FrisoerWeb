
using System.ComponentModel.DataAnnotations;
using KlasseLib;

using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FrisoerWeb.Pages
{
    public class LoginModel : PageModel
    {
        // De eksisterende sessionsnøgler til kunder
        public const string SessionKundeId = "UserId";
        public const string SessionKundeNavn = "UserNavn";

        // Nye sessionsnøgler til medarbejdere
        public const string SessionMedarbejderId = "MedarbejderId";
        public const string SessionMedarbejderNavn = "MedarbejderNavn";
        public const string SessionErAdmin = "ErAdmin";
        public const string SessionErFrisoer = "ErFrisoer";

        private readonly UserRepository _userRepository;

        private readonly PasswordHasher<LoginUser> _hasher =
            new PasswordHasher<LoginUser>();

        public LoginModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [BindProperty]
        [Required(ErrorMessage = "E-mail skal udfyldes")]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Adgangskode skal udfyldes")]
        [DataType(DataType.Password)]
        public string Adgangskode { get; set; } = "";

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

            LoginUser? user = _userRepository.GetByEmail(Email);

            bool korrekt = user != null &&
                _hasher.VerifyHashedPassword(
                    user, user.password, Adgangskode)
                != PasswordVerificationResult.Failed;

            if (!korrekt)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Forkert e-mail eller adgangskode");

                return Page();
            }

            // Rydder en eventuel tidligere login-session
            HttpContext.Session.Clear();

            // Hvis brugeren er administrator
            if (user!.erAdmin)
            {
                HttpContext.Session.SetInt32(
                    SessionMedarbejderId, user.userId);

                HttpContext.Session.SetString(
                    SessionMedarbejderNavn, user.name);

                HttpContext.Session.SetString(
                    SessionErAdmin, "true");

                HttpContext.Session.SetString(
                    SessionErFrisoer, user.erFrisoer ? "true" : "false");

                return RedirectToPage("/Admin/Index");
            }

            // Hvis brugeren er frisør
            if (user.erFrisoer)
            {
                HttpContext.Session.SetInt32(
                    SessionMedarbejderId, user.userId);

                HttpContext.Session.SetString(
                    SessionMedarbejderNavn, user.name);

                HttpContext.Session.SetString(
                    SessionErAdmin, "false");

                HttpContext.Session.SetString(
                    SessionErFrisoer, "true");

                return RedirectToPage("/Frisoer/Index");
            }

            // Hvis brugeren er kunde
            if (user.rolle == "Kunde")
            {
                HttpContext.Session.SetInt32(
                    SessionKundeId, user.userId);

                HttpContext.Session.SetString(
                    SessionKundeNavn, user.name);

                if (!string.IsNullOrEmpty(ReturnUrl) &&
                    Url.IsLocalUrl(ReturnUrl))
                {
                    return LocalRedirect(ReturnUrl);
                }

                return RedirectToPage("/Index");
            }

            ModelState.AddModelError(
                string.Empty, "Brugeren har ingen gyldig rolle");

            return Page();
        }

        // Log ud
        public IActionResult OnPostLogud()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
