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
        // Sessionsnøgler til kunder
        public const string SessionKundeId = "UserId";
        public const string SessionKundeNavn = "UserNavn";

        // Sessionsnøgler til medarbejdere (frisør og admin)
        public const string SessionMedarbejderId = "MedarbejderId";
        public const string SessionMedarbejderNavn = "MedarbejderNavn";

        // Hvilken rolle brugeren er logget ind som: "Kunde", "Frisoer" eller "Admin"
        public const string SessionRolle = "Rolle";

        public const string RolleKunde = "Kunde";
        public const string RolleFrisoer = "Frisoer";
        public const string RolleAdmin = "Admin";

        private readonly UserRepository _userRepository;

        private readonly PasswordHasher<LoginUser> _hasher = new PasswordHasher<LoginUser>();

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

        // Hvad brugeren vil logge ind som
        [BindProperty(SupportsGet = true)]
        [Required(ErrorMessage = "Vælg hvad du vil logge ind som")]
        public string LoginSom { get; set; } = RolleKunde;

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

            if (user == null ||
                _hasher.VerifyHashedPassword(user, user.password, Adgangskode) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "Forkert e-mail eller adgangskode");
                return Page();
            }

            // Tjekker at brugeren har den rolle der er valgt
            if (LoginSom == RolleFrisoer && !user.erFrisoer)
            {
                ModelState.AddModelError(string.Empty, "Du har ikke adgang som frisør");
                return Page();
            }
            else if (LoginSom == RolleAdmin && !user.erAdmin)
            {
                ModelState.AddModelError(string.Empty, "Du har ikke adgang som administrator");
                return Page();
            }
            else if (LoginSom == RolleKunde && user.rolle != RolleKunde)
            {
                ModelState.AddModelError(string.Empty, "Du har ikke en kundebruger");
                return Page();
            }
            else if (LoginSom != RolleKunde && LoginSom != RolleFrisoer && LoginSom != RolleAdmin)
            {
                ModelState.AddModelError(string.Empty, "Vælg hvad du vil logge ind som");
                return Page();
            }

            // Rydder en eventuel tidligere login-session
            HttpContext.Session.Clear();
            HttpContext.Session.SetString(SessionRolle, LoginSom);

            if (LoginSom == RolleKunde)
            {
                HttpContext.Session.SetInt32(SessionKundeId, user.userId);
                HttpContext.Session.SetString(SessionKundeNavn, user.name);

                if (!string.IsNullOrEmpty(ReturnUrl) && Url.IsLocalUrl(ReturnUrl))
                {
                    return LocalRedirect(ReturnUrl);
                }

                return RedirectToPage("/Index");
            }

            // Frisør eller admin
            HttpContext.Session.SetInt32(SessionMedarbejderId, user.userId);
            HttpContext.Session.SetString(SessionMedarbejderNavn, user.name);

            if (LoginSom == RolleAdmin)
            {
                return RedirectToPage("/Admin");
            }
            return RedirectToPage("/Frisoer");
        }

        // Log ud
        public IActionResult OnPostLogud()
        {
            HttpContext.Session.Clear();
            return RedirectToPage("/Index");
        }
    }
}
