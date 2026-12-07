using System.ComponentModel.DataAnnotations;
using KlasseLib;
using KlasseLib.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace FrisoerWeb.Pages.Admin
{
    // Ændrer en kundes navn og telefonnummer. Kun admin kan bruge siden
    public class RedigerKundeModel : MedarbejderPageModel
    {
        private readonly UserRepository _userRepository;

        public RedigerKundeModel(UserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        // Id på den kunde der ændres, kommer fra linket
        [BindProperty(SupportsGet = true)]
        public int Id { get; set; }

        // Felterne i formularen. Længderne passer til databasen
        [BindProperty]
        [Required(ErrorMessage = "Navn skal udfyldes")]
        [StringLength(50, ErrorMessage = "Navn må højst være 50 tegn")]
        public string Navn { get; set; } = "";

        [BindProperty]
        [Required(ErrorMessage = "Telefon skal udfyldes")]
        [Phone(ErrorMessage = "Telefonnummeret er ikke gyldigt")]
        [StringLength(10, ErrorMessage = "Telefon må højst være 10 tegn")]
        public string Telefon { get; set; } = "";

        // Viser formularen udfyldt med de nuværende værdier
        public IActionResult OnGet()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            LoginUser? kunde = HentKunde();
            if (kunde == null)
            {
                return NotFound();
            }

            Navn = kunde.name;
            Telefon = kunde.phoneNumber;
            return Page();
        }

        // Admin har trykket på Gem ændringer
        public IActionResult OnPost()
        {
            if (!HarAdgang(LoginModel.RolleAdmin))
            {
                return SendTilLogin(LoginModel.RolleAdmin);
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            LoginUser? kunde = HentKunde();
            if (kunde == null)
            {
                return NotFound();
            }

            // E-mail og adgangskode er de samme
            kunde.name = Navn.Trim();
            kunde.phoneNumber = Telefon.Trim();
            _userRepository.Update(kunde);

            TempData["Besked"] = kunde.name + " er ændret.";
            return RedirectToPage("/Admin/Kunder");
        }

        // Finder kunden - null hvis brugeren ikke findes eller ikke er kunde
        private LoginUser? HentKunde()
        {
            LoginUser? kunde = _userRepository.GetById(Id);
            if (kunde == null || kunde.rolle != LoginModel.RolleKunde)
            {
                return null;
            }
            return kunde;
        }
    }
}
